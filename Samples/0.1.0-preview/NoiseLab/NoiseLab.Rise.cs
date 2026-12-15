using UnityEngine;

// H2c-b (PL-14): the sea rises over a land already carved. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5b.
//
// - Two levels. carveLevel: the one Flood finds; the erosion, the cuts of the bands, the rank of a height and
//   the plates read it, always. threshold: where the water is now, carveLevel + Sea rise; all the rest reads it
//   (coast, ocean, currents, climate, inland seas, rivers, lakes, pictures).
// - So moving the sea never erodes again (D-H2-15): the rain that carved is the one of the original
//   level, and what is shown has the climate of the new one.
// - The base and the erosion run inside a CarveScope, which puts threshold back to carveLevel while it
//   lasts: their code is the same as before and cannot read the new level by mistake.
// - The ocean used to read the unworn heights, because the erosion does not move the coast. With the sea
//   up it does: the water goes into the valleys, so it reads the worn ones (Drowned).
// - Only up (D-H2-16): under the original level there is no carved land to show.
// - At 0 the two levels are the same number: the same bits as before.
public partial class NoiseLab
{
    const float SeaRiseMost = 0.15f;
    [SerializeField, Range(0f, SeaRiseMost)] float seaRise = 0f; // in height units, over the level of the cuts

    float carveLevel;   // the sea level the land was carved with
    bool carving;       // inside a CarveScope

    bool RiseOn => seaRise > 0f && RiversAvailable;
    bool Drowned => RiseOn && !carving; // what is being computed is the world with the sea up

    string RiseKey() => RiseOn ? $"|sr{F(seaRise)}" : "";

    // Where the water is now. The water line of the bands goes with it; the other cuts do not.
    void SetSeaLevel()
    {
        threshold = RiseOn ? carveLevel + seaRise : carveLevel;
        edges[WaterBands - 1] = threshold;
    }

    readonly struct CarveScope : System.IDisposable
    {
        readonly NoiseLab lab;
        readonly float level;
        readonly bool was;

        public CarveScope(NoiseLab lab)
        {
            this.lab = lab;
            level = lab.threshold;
            was = lab.carving;
            lab.threshold = lab.carveLevel;
            lab.carving = true;
        }

        public void Dispose()
        {
            lab.threshold = level;
            lab.carving = was;
        }
    }

    // The planet grid as the rivers left it at this Age; with no erosion, the unworn one.
    float[] WornHeights()
    {
        if (!DeltasOn) return WornLand();
        EnsureDeltas(); // H4a
        return deltaWorn;
    }

    // Before the deltas.
    float[] WornLand()
    {
        EnsureBase();
        if (!ErosionOn) return baseHeight;
        EnsureErosion();
        var worn = new float[RiverW * RiverH];
        for (int i = 0; i < worn.Length; i++)
            worn[i] = baseHeight[i] < carveLevel ? baseHeight[i] : carveLevel + (baseHeight[i] - carveLevel) * erosionKeep[i] + sedimentAt[i];
        if (!RiseOn) return worn;
        // The maps read the erosion through a smooth curve, so a valley one cell wide is shallower on them than
        // here, and the sea would cover it here and not there: the rivers would end inland. So which cells are
        // sea is what the maps say at their centre; a valley floor that stays dry is kept just over the water.
        var seen = (float[])baseHeight.Clone();
        ApplyKeep(seen, RiverW, 0.5f / RiverPerView, -LatitudeSpan + 0.5f / RiverPerView, 1f / RiverPerView, useBurst);
        float level = carveLevel + seaRise;
        for (int i = 0; i < worn.Length; i++)
            worn[i] = seen[i] < level ? Mathf.Min(worn[i], seen[i]) : Mathf.Max(worn[i], level + InlandRise);
        return worn;
    }

    // The view, once worn: the share of water is the one of the sea as it is now.
    void RiseView()
    {
        if (!RiseOn && !DeltasOn) return;
        int under = 0;
        foreach (float v in values) if (v < threshold) under++;
        waterFraction = (float)under / values.Length;
    }

    float seaRiseWaiting;
    bool seaRiseHeld;

    // As the erosion's sliders, it waits for the finger to lift: the ocean, the climate and the rivers are computed again.
    void SeaRiseSlider()
    {
        if (!seaRiseHeld) seaRiseWaiting = seaRise;
        bool before = GUI.changed;
        GUI.changed = false;
        seaRiseWaiting = Mathf.Round(Slider("Sea rise", seaRiseWaiting, 0f, SeaRiseMost, "0.000",
            "How much the sea has come up since the land was carved. 0 = the level the rivers worked with. Higher: it goes into the valleys and over the plains, hills are left as islands, and a lake near the coast may become a gulf. With Age there are valleys to fill. The land is not carved again. Applied when you let go.", 0.005f) * 200f) / 200f;
        if (GUI.changed) seaRiseHeld = true;
        GUI.changed = before;
        if (!seaRiseHeld || GUIUtility.hotControl != 0) return;
        seaRiseHeld = false;
        if (seaRise == seaRiseWaiting) return;
        seaRise = seaRiseWaiting;
        GUI.changed = true;
    }

    string riseText = "", riseTextKey;

    string RiseSummary()
    {
        if (!RiseOn) return "";
        string key = $"{BaseClimateKey()}{ErosionKey()}{RiseKey()}";
        if (riseTextKey == key) return riseText; // the panel asks several times per frame
        float[] worn = WornLand();
        float level = carveLevel + seaRise;
        int land = 0, under = 0, joined = 0;
        foreach (float h in worn)
        {
            if (h < carveLevel) continue;
            land++;
            if (h < level) under++;
        }
        string seas = "";
        if (InlandOn)
        {
            int[] was = LabelSeas(worn, carveLevel, out var cellsWas, useBurst), now = LabelSeas(worn, level, out _, useBurst);
            var open = new bool[cellsWas.Length];
            for (int i = 0; i < was.Length; i++)
                if (was[i] > 0 && now[i] == 0 && !open[was[i]]) { open[was[i]] = true; joined++; }
            seas = $"; {joined} of {cellsWas.Length - 1} inland seas are now part of the ocean";
        }
        riseTextKey = key;
        return riseText = $"sea {seaRise.ToString("0.000", Inv)} over the level of the carving: {(land > 0 ? 100f * under / land : 0f).ToString("0.0", Inv)}% of the land is under water{seas}";
    }

    // Burst check, sea rise: the carving is the same with the sea where it was, and the water only covers.
    string RiseCheck()
    {
        if (!RiseOn) return "";
        int differ = 0, back = 0, dry = 0;
        if (ErosionOn)
        {
            var a = Erode(true, out var sa);
            float keep = seaRise;
            seaRise = 0f;
            SetSeaLevel();
            var b = Erode(true, out var sb);
            seaRise = keep;
            SetSeaLevel();
            for (int k = 0; k < a.Length; k++)
                for (int i = 0; i < a[k].Length; i++) if (a[k][i] != b[k][i] || sa[k][i] != sb[k][i]) differ++;
        }
        EnsureRivers();
        for (int i = 0; i < riverHeight.Length; i++)
        {
            if (baseHeight[i] < carveLevel && riverHeight[i] >= threshold && !(DeltasOn && deltaFrom[i] < threshold)) back++; // but for the deltas
            if (riverHeight[i] < threshold && !SeaCell(i) && rivers.lake[i] < 0) dry++;
        }
        return $"\nsea rise: carving values that differ with the sea at its first level {differ}; cells of the first sea that are land {back}; cells under the level that are neither sea nor lake {dry}; {RiseSummary()}";
    }
}
