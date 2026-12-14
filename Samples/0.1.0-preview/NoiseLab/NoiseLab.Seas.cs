using UnityEngine;

// H2c-a (PL-14): seas with no way to the ocean are lakes. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5b.
//
// - On the planet grid, the cells under the sea level form bodies. The largest, any other of at
//   least OceanFrom cells, and those that reach a pole (the grid ends there, so nobody knows) are
//   ocean. The rest are inland seas, and for the rivers and lakes they are ground under the sea level:
//   the fill, the drainage and the balance of H1b run over them as over any hollow. So they
//   can overflow (fresh, with a river out), shrink under the sea level (as the Caspian) or dry out.
// - Their rain is that of their shore, the mean of the body. The climate gives the most rain over any water
//   (the air there is full), and with it almost none of them would ever shrink.
// - What does not change: the ocean and its currents, and the climate (an inland sea still moistens the air).
// - Those that overflow cut their way out during the erosion (D-H2-14), so with Age they come down toward the
//   sea level; not under it, so they never drain. Which ones overflow is settled once, on the uneroded
//   relief (InlandOverflow). The rest are, for the erosion, where the rivers end, as the ocean.
// - On the maps, after the climate, the points of an inland sea are raised to just above the sea level,
//   so that all that asks "is this sea?" says no. Their real depth is kept apart (viewBed, bigBed) for
//   the level of the water. Price: a dry bed has no relief.
public partial class NoiseLab
{
    const int OceanFrom = RiverW * RiverH / 100;   // coarse cells: 1 % of the planet, about 8 million km²
    const float InlandRise = 1e-4f;                // above the sea level, where an inland sea is drawn as ground

    [SerializeField] bool inlandSeas = false;      // false = every water under the sea level is ocean: the same bits as before H2c

    bool InlandOn => inlandSeas && RiversAvailable;

    int[] seaBody;             // per coarse cell: 0 = ocean, 1 and up = an inland sea, −1 = land. null = off
    int[] seaCells;            // per body
    float[] seaRain;           // per body: the rain of its shore
    string seaBodyKey, lakeRainKey;
    float[] lakeRain;          // the rain the rivers and the lakes read: riverRain, but for the inland seas

    int[] viewInland, bigInland;   // per pixel: its inland sea, 0 = none. null = off
    float[] viewBed, bigBed;       // the heights before raising them. null = off
    byte[] viewInlandWater;        // the water of those lakes, drawn also without the Rivers layer

    // Sea of the coarse grid that is not an inland sea.
    bool SeaCell(int i) => riverHeight[i] < threshold && (seaBody == null || seaBody[i] == 0);

    void EnsureInland(string heightKey, string climateKey)
    {
        if (!InlandOn)
        {
            seaBody = null;
            lakeRain = riverRain;
            lakeRainKey = null;
            return;
        }
        string key = $"{heightKey}|{F(threshold)}"; // the erosion does not move the coast, but the key may carry it
        if (seaBody == null || seaBodyKey != key)
        {
            seaBody = LabelSeas(riverHeight, threshold, out seaCells);
            seaBodyKey = key;
            lakeRainKey = null;
        }
        if (lakeRainKey == climateKey) return;
        int bodies = seaCells.Length;
        var sum = new double[bodies];
        var count = new int[bodies];
        for (int i = 0; i < seaBody.Length; i++)
        {
            if (seaBody[i] >= 0) continue;
            for (int d = 0; d < 8; d++)
            {
                int k = RiverFlowJob.Neighbour(i % RiverW, i / RiverW, d, RiverW, RiverH, true);
                if (k < 0 || seaBody[k] <= 0) continue;
                sum[seaBody[k]] += riverRain[i];
                count[seaBody[k]]++;
            }
        }
        seaRain = new float[bodies];
        for (int b = 1; b < bodies; b++) seaRain[b] = count[b] > 0 ? (float)(sum[b] / count[b]) : 0f;
        lakeRain = (float[])riverRain.Clone();
        for (int i = 0; i < lakeRain.Length; i++) if (seaBody[i] > 0) lakeRain[i] = seaRain[seaBody[i]];
        lakeRainKey = climateKey;
    }

    // For the erosion: what each cell of the inland seas that overflow adds to the water on its way out (rain less
    // what open water evaporates; it can be negative). NaN = any other cell. null = there are none.
    float[] InlandOverflow()
    {
        if (!InlandOn) return null;
        // The lakes of the uneroded planet, without touching what the maps are using.
        var keep = (riverHeight, riverTemp, riverRain, lakeRain, lakeRainKey, seaBody, seaCells, seaRain, seaBodyKey);
        riverHeight = baseHeight;
        riverTemp = baseTemp;
        riverRain = baseRain;
        EnsureInland(baseHeightKey, baseClimateKey);
        float[] loss = LakeLoss(), spare = null;
        var net = ComputeRivers(RiverRunoff(), loss, true, useBurst);
        for (int i = 0; i < seaBody.Length; i++)
        {
            if (seaBody[i] <= 0 || net.closed[net.lake[i]]) continue;
            if (spare == null)
            {
                spare = new float[seaBody.Length];
                for (int k = 0; k < spare.Length; k++) spare[k] = float.NaN;
            }
            spare[i] = -loss[i];
        }
        (riverHeight, riverTemp, riverRain, lakeRain, lakeRainKey, seaBody, seaCells, seaRain, seaBodyKey) = keep;
        return spare;
    }

    // Bodies of water, joined by any of the eight neighbours (as the water runs).
    static int[] LabelSeas(float[] height, float level, out int[] bodyCells)
    {
        int cells = RiverW * RiverH;
        var body = new int[cells];
        var stack = new int[cells];
        var size = new System.Collections.Generic.List<int>();
        var pole = new System.Collections.Generic.List<bool>();
        for (int i = 0; i < cells; i++) body[i] = height[i] < level ? -2 : -1; // −2: not known yet
        for (int s = 0; s < cells; s++)
        {
            if (body[s] != -2) continue;
            int id = size.Count, top = 0, n = 0;
            bool atPole = false;
            body[s] = id;
            stack[top++] = s;
            while (top > 0)
            {
                int c = stack[--top];
                n++;
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(c % RiverW, c / RiverW, d, RiverW, RiverH, true);
                    if (k < 0) { atPole = true; continue; }
                    if (body[k] != -2) continue;
                    body[k] = id;
                    stack[top++] = k;
                }
            }
            size.Add(n);
            pole.Add(atPole);
        }
        int largest = 0;
        for (int b = 0; b < size.Count; b++) largest = Mathf.Max(largest, size[b]);
        var name = new int[size.Count];
        var kept = new System.Collections.Generic.List<int> { 0 };
        for (int b = 0; b < size.Count; b++)
        {
            if (pole[b] || size[b] >= OceanFrom || size[b] == largest) { kept[0] += size[b]; continue; }
            name[b] = kept.Count;
            kept.Add(size[b]);
        }
        for (int i = 0; i < cells; i++) if (body[i] >= 0) body[i] = name[body[i]];
        bodyCells = kept.ToArray();
        return body;
    }

    // The inland sea a point under the sea level belongs to, 0 = none: that of the nearest sea cell
    // of the four around it. With none near (a bay the coarse grid does not see), the lake that covers them,
    // or the nearest sea cell a little farther.
    int InlandAt(float x, float y)
    {
        float gx = (x - PlanetPeriod * Mathf.Floor(x / PlanetPeriod)) * RiverPerView - 0.5f;
        float gy = (y + LatitudeSpan) * RiverPerView - 0.5f;
        int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy), found = -1, flooded = 0;
        float nearest = float.MaxValue;
        for (int k = 0; k < 4; k++)
        {
            int cx = x0 + (k & 1), cy = y0 + (k >> 1);
            if (cy < 0 || cy >= RiverH) continue;
            int c = cy * RiverW + (cx + RiverW) % RiverW;
            int id = rivers.lake[c];
            if (id >= 0) flooded = Mathf.Max(flooded, rivers.lakeSea[id]);
            if (seaBody[c] < 0) continue;
            float dx = gx - cx, dy = gy - cy, far = dx * dx + dy * dy;
            if (far < nearest) { nearest = far; found = seaBody[c]; }
        }
        if (found >= 0) return found;
        if (flooded > 0) return flooded;
        // A thin bay a little farther from its sea: the nearest sea cell within two more cells.
        for (int cy = Mathf.Max(0, y0 - 2); cy <= Mathf.Min(RiverH - 1, y0 + 3); cy++)
            for (int cx = x0 - 2; cx <= x0 + 3; cx++)
            {
                int c = cy * RiverW + (cx + RiverW) % RiverW;
                float dx = gx - cx, dy = gy - cy, far = dx * dx + dy * dy;
                if (seaBody[c] >= 0 && far < nearest) { nearest = far; found = seaBody[c]; }
            }
        return Mathf.Max(0, found);
    }

    // Raises the points of the inland seas in a w-wide grid whose first one is (x, y), and says
    // which sea each one was.
    int[] RaiseInland(float[] heights, int w, float x, float y, float step)
    {
        EnsureRivers();
        var which = new int[heights.Length];
        for (int i = 0; i < heights.Length; i++)
        {
            if (heights[i] >= threshold) continue;
            which[i] = InlandAt(x + i % w * step, y + i / w * step);
            if (which[i] > 0) heights[i] = threshold + InlandRise;
        }
        return which;
    }

    // The moisture of a dry bed: the rain of the shore, with Aridity as any other land (PL-16).
    float BedMoisture(int body, float temperature) =>
        Mathf.Clamp01(seaRain[body] + (temperature >= AridityFrom ? aridity * (0.5f - temperature) : 0f));

    // The view, after its climate and before what reads it.
    void InlandView()
    {
        viewInland = null;
        viewBed = null;
        viewInlandWater = null;
        if (!InlandOn) return;
        viewBed = (float[])values.Clone();
        float step = 1f / sampleN, x = offset.x + 0.5f * step, y = offset.y + 0.5f * step;
        viewInland = RaiseInland(values, sampleN, x, y, step);
        viewInlandWater = new byte[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] < threshold) continue;
            if (viewInland[i] > 0) moist[i] = BedMoisture(viewInland[i], temp[i]);
            byte lake = LakeIn(viewBed[i] - threshold, x + i % sampleN * step, y + i / sampleN * step, out int id);
            if (id >= 0 && rivers.lakeSea[id] > 0) viewInlandWater[i] = lake;
        }
    }

    // The big pictures of the land without the Rivers layer: the inland seas still show as water.
    Color32 WithInland(Color32 c, int i)
    {
        if (bigInland == null) return c;
        float step = (float)bigScale / bigW;
        byte lake = LakeIn(bigBed[i] - threshold, bigOrigin.x + (i % bigW + 0.5f) * step, bigOrigin.y + (i / bigW + 0.5f) * step, out int id);
        return id >= 0 && rivers.lakeSea[id] > 0 && (bigScale < WorldScale || bigInland[i] > 0) ? WithWater(c, lake, 0f) : c;
    }

    string inlandText = "", inlandTextKey;

    string InlandSummary()
    {
        if (!InlandOn || rivers == null || seaBody == null || rivers.lakeSea == null) return "";
        if (inlandTextKey == riverFlowKey) return inlandText; // the panel asks several times per frame
        inlandTextKey = riverFlowKey;
        return inlandText = InlandText();
    }

    string InlandText()
    {
        int open = 0, closed = 0, dry = 0, best = 0;
        for (int k = 0; k < rivers.lakes; k++)
        {
            if (rivers.lakeSea[k] == 0) continue;
            if (!rivers.closed[k]) open++;
            else if (rivers.water[k] <= RiverLakesJob.NoWater) dry++;
            else closed++;
        }
        for (int b = 1; b < seaCells.Length; b++) if (best == 0 || seaCells[b] > seaCells[best]) best = b;
        string text = $"inland seas: {seaCells.Length - 1} in {open + closed + dry} lakes; {open} overflow, {closed} shrink (salt), {dry} dry";
        if (best == 0) return text;
        int cell = -1;
        for (int i = 0; i < seaBody.Length; i++) if (seaBody[i] == best && (cell < 0 || riverHeight[i] < riverHeight[cell])) cell = i;
        int id = rivers.lake[cell];
        float km2 = RiverCellKm * RiverCellKm * 1e-3f;
        string now = id < 0 ? "no lake" : rivers.water[id] <= RiverLakesJob.NoWater ? "dry"
            : $"now {rivers.waterCells[id] * km2:0} thousand, {(rivers.closed[id] ? "salt" : "overflows")}, water at {rivers.water[id]:+0.000;-0.000} from the sea level";
        return text + $". The largest: {seaCells[best] * km2:0} thousand km² under the sea level, bottom at {riverHeight[cell] - threshold:0.000}, " +
               $"x {R2(WrapX((cell % RiverW + 0.5f) / RiverPerView)).ToString(Inv)}, y {R2((cell / RiverW + 0.5f) / RiverPerView - LatitudeSpan).ToString(Inv)}; {now}";
    }

    void InlandToggle()
    {
        inlandSeas = GUILayout.Toggle(inlandSeas, new GUIContent(" Inland seas",
            "Water under the sea level that never reaches the ocean is a lake, with what comes in against what evaporates. Cool and rainy: it overflows, floods the land around it and, with Age, cuts its way out and comes down. Raise Evaporation and it turns salt and shrinks, also under the sea level, until only its bed is left. Off = it is sea, with currents."), GUILayout.Height(30f));
        if (InlandOn) GUILayout.Label(InlandSummary());
    }

    // Burst check, inland seas: the same world pixels in a view moved a quarter, and no lake that
    // holds water over its way out. The jobs themselves are compared in RiverCheck.
    string InlandCheck()
    {
        if (!InlandOn) return "";
        EnsureRivers();
        int n = resolution, shift = n / 4, moved1 = 0, under = 0, loose = 0;
        float step = 1f / n, x = offset.x + 0.5f * step, y = offset.y + 0.5f * step, x1 = offset.x + (float)shift / n;
        float[] here = RiverHeights(offset.x, offset.y, n, n, step), there = RiverHeights(x1, offset.y, n, n, step);
        ErodeHeights(here, n, x, y, step);
        ErodeHeights(there, n, x1 + 0.5f * step, y, step);
        int[] a = RaiseInland(here, n, x, y, step), b = RaiseInland(there, n, x1 + 0.5f * step, y, step);
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] > 0) under++;
            if (i % n >= shift && a[i] != b[i - shift]) moved1++;
        }
        for (int i = 0; i < seaBody.Length; i++)
            if (seaBody[i] > 0 && (rivers.lake[i] < 0 || rivers.water[rivers.lake[i]] > rivers.filled[i] + 1e-6f)) loose++;
        return $"\ninland seas: {under} of {a.Length} view pixels; moved a quarter: {moved1} change; cells without a lake or over their brim: {loose}; {InlandSummary()}";
    }
}
