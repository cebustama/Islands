using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// PL-14: where an adventure begins. Design: Documentation~/research/2026-12-23-goal-and-cold.md, «Segunda vuelta». Asked for by Claudio
// (2026-12-23): start at interesting places, and be able to choose.
//
// - Rapid (asked for by Claudio, 2026-12-23): on the bank, beside the white water of a gorge (NoiseLab.Narrows). Not one of the surprises, so
//   that the adventures there were begin where they did.
// - Coast, summit, shelter or valley; Surprise draws one of the four from the seed and the number; Anywhere is the start of before.
// - In two scales: the planet's grid (39 km) says where to look: mild that day, and by the sea or with relief; one tile of the ground
//   (9.8 km, cells of 38 m) says the spot. Only a shelter needs the cells of 1.19 m as well, at the steepest spots of that tile.
// - The last word is still the window's (NoiseLab.Adventure): dry, and where the body holds its own heat.
public partial class NoiseLab
{
    const int StartSurprise = 0, StartAnywhere = 1, StartCoast = 2, StartSummit = 3, StartShelter = 4, StartValley = 5, StartRapid = 6, StartHere = 7, StartStory = 8, StartSlope = 9;
    static readonly string[] StartNames = { "surprise", "anywhere", "coast", "summit", "shelter", "valley", "rapid", "here", "place", "slope" };
    static readonly string[] StartSays = { "", "", "you wake on a coast", "you wake on a summit", "you wake under a rock shelter", "you wake in a valley", "you wake by a rapid", "you wake where you chose", "you wake near a place with a story", "you wake at the foot of a slope" };
    const int StartKindUse = 4999, StartSpotUse = 4900;   // draws (AdventureRule.Draw) that neither the places nor the goals use
    const double StartRelief = 250.0;                     // metres between cells of the planet's grid, to look there for a summit, a shelter or a valley (ours)
    const double SummitRises = 30.0, ValleySinks = 12.0;  // metres: over the mean of its tile; under both its sides 380 m away (ours: the land is gentle)
    const int SlopeRuns = 2;                              // cells of 38 m that a slope goes on climbing for
    double slopeLeast = SlopeSteep;                       // first one where one slips; if there is none, any slope
    const double SlopeSteep = 0.17, SlopeLeast = 0.10, SlopeEnough = 0.25, SlopeMost = 0.60; // rise over run of each: over StaffSlope; no better from here; rock
    const int ShelterSpots = 3;                           // steepest spots of a tile looked at closely
    const int StartTiles = 8, StartGroup = 12;           // and of so many places that promise, those with most relief first
    // StartTiles: tiles of the ground looked at, at most, 0.25 s each on the PC; twice as many when a shelter is asked for, which are rare.
    const double StartWarm = 13.0;                        // °C of the day's mean, to look there for a summit or a shelter: it is colder up there (ours)

    const float RapidAround = 0.03f;                      // views, 39 km: how far from a cell with a river its gorges are looked for
    const double RapidRuns = 2.0;                         // m/s in the window, at least: the water one hears

    // A place chosen by hand (Claudio, 2026-12-23): the middle of the view of the tools (Play here), or a tap on the planet of Home.
    const string HereKey = "NoiseLab.here", HereLastKey = "NoiseLab.hereLast"; // seed; x; y, in cells: the one chosen, and that of the last game
    (int seed, long x, long y) hereChosen, herePlays;
    bool HereSet => hereChosen.seed == seed && hereChosen != default;

    static (int, long, long) ReadHere(string key)
    {
        string[] by = PlayerPrefs.GetString(key, "").Split(';');
        return by.Length == 3 && int.TryParse(by[0], out int s) && long.TryParse(by[1], out long x) && long.TryParse(by[2], out long y) ? (s, x, y) : default;
    }

    static void WriteHere(string key, (int seed, long x, long y) at)
    {
        PlayerPrefs.SetString(key, string.Join(";", at.seed.ToString(Inv), at.x.ToString(Inv), at.y.ToString(Inv)));
        PlayerPrefs.Save();
    }

    void ChooseHere(long x, long y)
    {
        hereChosen = (seed, x, y);
        WriteHere(HereKey, hereChosen);
        gameStart = StartHere;
    }

    // The picture is centred on who walks and it does not pass a pole, so one walks from half a view off the one to half a view off the other (84.4° of
    // latitude). The tiles past that are not made with the view on them, and the ground breaks in a straight line there (232 mm a cell, against 0.1 to 0.4
    // elsewhere): one stops before it can be seen. Found by Claudio on 2026-12-26: a start farther north was left on that last row, with the next place beyond it.
    const long EndRoom = 96, WalkSouth = UnitsPerView / 2 / WalkCell + EndRoom, WalkNorth = ((long)(2f * LatitudeSpan) * UnitsPerView - UnitsPerView / 2) / WalkCell - EndRoom;
    static bool Walkable(long y) => y > WalkSouth && y < WalkNorth;
    static bool StartsAt(int gy) => gy > RiverPerView / 2 && gy < RiverH - RiverPerView / 2 - 1; // a row of the planet's grid, 39 km: none that touches those ends

    // The cell nearest to it, within its window, where one can stand: the weather there is what it is.
    bool FindHere(int number)
    {
        if (herePlays.seed != seed) return false;
        adventureTried = 1;
        long y = System.Math.Min(System.Math.Max(herePlays.y, WalkSouth + 2 * WalkN), WalkNorth - 2 * WalkN); // off the ends of what can be walked
        WhenAt(number, (y * (double)WalkCell / UnitsPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan);
        StandOn(herePlays.x, y);
        MakeBigPicture(WalkScale);
        if (!WalkWindowReady || !StartCell(false, out int k)) return false;
        StandOn(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross);
        return true;
    }

    // What one wakes with, over what everybody has: what that place asks for (Claudio, 2026-12-26: up on a hillside there was no stick to be found).
    void StartKit(int kind)
    {
        if (kind == StartSlope) { has[Stick] = 2; rightHand = held = Stick; }
        else if (kind == StartRapid) { has[Stick] = 1; rightHand = held = Stick; }
        else if (kind == StartSummit || kind == StartShelter) has[Stick] = FireTakes;
    }

    int startKind;          // the button
    int adventureKind = StartAnywhere; // of the adventure being played
    int startTiles, startCold; // tiles of the ground looked at; spots found where the body would not hold its heat
    readonly List<(int at, double relief)> startGroup = new List<(int, double)>();
    bool startSame;         // Same place: that kind again, whatever the button says

    void StartButton()
    {
        if (GUILayout.Button(new GUIContent("Start: " + StartNames[startKind], "Where the next adventure begins: a coast, the top of a mountain, under a rock shelter, the bottom of a valley, the foot of a slope, anywhere mild, or the bank of a rapid (that needs Narrows and Rapids over 0). Surprise = one of the first four, by the number of the adventure. It looks for some seconds; where it finds none, a surprise is a valley and the others are anywhere."), GUILayout.MinWidth(90f), GUILayout.MaxWidth(170f), GUILayout.Height(30f)))
            startKind = (startKind + 1) % StartNames.Length;
    }

    int StartKindOf(int number) => startKind == StartSurprise ? StartCoast + (int)(AdventureRule.Draw(seed, number, StartKindUse) % 4u) : startKind;

    // Is it worth making a tile of the ground there? By the planet's grid only. relief: metres between that cell and its neighbours.
    bool StartPromises(int kind, int gx, int gy, out double relief)
    {
        relief = 0.0;
        int West = (gx + RiverW - 1) % RiverW, East = (gx + 1) % RiverW, row = gy * RiverW;
        if (kind == StartRapid) return rivers.flow[row + gx] * CellFlow >= riverFrom;
        if (kind == StartCoast) return seaFar[row + West] < 0.5f || seaFar[row + East] < 0.5f || seaFar[row - RiverW + gx] < 0.5f || seaFar[row + RiverW + gx] < 0.5f;
        float low = riverHeight[row + gx], high = low;
        foreach (int n in new[] { row + West, row + East, row - RiverW + gx, row + RiverW + gx }) { low = Mathf.Min(low, riverHeight[n]); high = Mathf.Max(high, riverHeight[n]); }
        relief = (high - low) * MetresPerHeight;
        return relief >= StartRelief;
    }

    // The place to look at next, of a list that is filled in the order drawn: by groups, the one with most relief first. A coast and a rapid have no
    // relief to go by: the order drawn. -1 = none left.
    int StartNext(int number, int kind, ref int look)
    {
        while (startGroup.Count < (kind == StartCoast || kind == StartRapid ? 1 : StartGroup) && look < AdventureLooks)
        {
            int at = (int)(AdventureRule.Draw(seed, number, 2 + look++) % (uint)(RiverW * RiverH)), gx = at % RiverW, gy = at / RiverW;
            if (seaFar[at] < 0.5f || !StartsAt(gy)) continue;
            double latitude = ((gy + 0.5) / RiverPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan;
            WhenAt(number, latitude); // NoiseLab.When
            double day = Celsius(riverTemp[at]) + seasons * SeasonRule.Air(latitude, seaFar[at] * KmPerView / RiverPerView, yearDay);
            if (day < (kind == StartSummit || kind == StartShelter ? StartWarm : AdventureRule.Coolest) || day > AdventureRule.Warmest) continue;
            if (StartPromises(kind, gx, gy, out double relief)) startGroup.Add((at, relief));
        }
        if (startGroup.Count == 0) return -1;
        int best = 0;
        for (int p = 1; p < startGroup.Count; p++) if (startGroup[p].relief > startGroup[best].relief) best = p;
        int place = startGroup[best].at;
        startGroup.RemoveAt(best);
        return place;
    }

    // Takes the view to a start of that kind. False: none in the tiles it may look at.
    bool FindPlace(int number, int kind)
    {
        if (kind == StartHere) return FindHere(number);
        if (kind == StartStory) return FindStory(number);
        if (kind == StartRapid && (narrows <= 0f || rapids <= 0f)) return false;
        EnsureSeaDistance();
        adventureTried = startTiles = startCold = 0;
        startGroup.Clear();
        int look = 0;
        while (startTiles < ((kind == StartShelter || kind == StartSlope) && startKind == kind ? 2 : 1) * StartTiles && adventureTried < AdventureWindows)
        {
            int at = StartNext(number, kind, ref look);
            if (at < 0) return false;
            startTiles++;
            WhenAt(number, ((at / RiverW + 0.5) / RiverPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan); // others were looked at since
            if (!StartSpot(kind, number, at % RiverW, at / RiverW, out long spotX, out long spotY)) continue;
            adventureTried++;
            StandOn(spotX, spotY);
            MakeBigPicture(WalkScale);
            if (!WalkWindowReady || heatAdds == null || !StartCell(true, out int k) || kind == StartRapid && !RapidInWindow()) { startCold++; continue; }
            StandOn(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross);
            return true;
        }
        return false;
    }

    // Beside a place with a story (NoiseLab.Places), in the tiles around where an adventure would begin anywhere.
    bool FindStory(int number)
    {
        int wanted = (int)(AdventureRule.Draw(seed, number, PlaceUse - 1) % (uint)Machines.Length); // looked for on the ground it asks for; if it is not there, another
        int ground = wanted == Hearth ? StartShelter : wanted == Thirst || wanted == DungHeap || wanted == PumaKill ? StartAnywhere : StartValley;
        if (ground == StartAnywhere || !FindPlace(number, ground)) FindStart(number);
        if (!StandNearPlace(wanted, false, number, 16, FloorDiv(WalkX, WalkN), FloorDiv(WalkY, WalkN))) return false;
        MakeBigPicture(WalkScale);
        if (!WalkWindowReady || heatAdds == null || !StartCell(false, out _)) return false;
        startTiles = placeLooked;
        return true;
    }

    // On the bank beside the white water of one of the gorges near there, on one side or the other.
    bool RapidSpot(int number, int gx, int gy, out long cellX, out long cellY)
    {
        cellX = cellY = 0;
        var near = GorgesNear((gx + 0.5f) / RiverPerView, (gy + 0.5f) / RiverPerView - LatitudeSpan, RapidAround, out _);
        if (near.Count == 0) return false;
        uint draw = AdventureRule.Draw(seed, number, StartSpotUse);
        Gorge g = near[(int)(draw % (uint)near.Count)];
        double length = System.Math.Sqrt(g.downX * g.downX + g.downY * g.downY);
        if (length <= 0.0) return false;
        double off = (0.5 * g.width * (1.0 + narrows * (g.factor - 1.0)) + 4.0) / (WalkMetres / WalkCell) * ((draw >> 16 & 1u) == 0u ? 1.0 : -1.0); // units; 4 m from the water
        cellX = FloorDiv((long)System.Math.Floor(g.whiteX - g.downY / length * off), WalkCell);
        cellY = FloorDiv((long)System.Math.Floor(g.whiteY + g.downX / length * off), WalkCell);
        return true;
    }

    bool RapidInWindow()
    {
        if (walkFlowX == null) return false;
        for (int k = 0; k < walkFlowX.Length; k++) if (WalkSpeedAt(k) >= RapidRuns) return true;
        return false;
    }

    // The heights of the tile of the ground that holds that point (in units), and its corner in cells of the ground.
    float[] StartTile(long x, long y, out long left, out long low)
    {
        left = FloorDiv(FloorDiv(x, GroundUnits), GroundCore) * GroundCore;
        low = FloorDiv(FloorDiv(y, GroundUnits), GroundCore) * GroundCore;
        EnsureGround(left, low, GroundCore, GroundCore);
        return CutGround(left, low, GroundCore, GroundCore, t => t.heights);
    }

    // The cell of 1.19 m of such a place near the middle of that cell of the planet's grid. False: there is none in the tile looked at.
    bool StartSpot(int kind, int number, int gx, int gy, out long cellX, out long cellY)
    {
        const long cell = UnitsPerView / RiverPerView;
        const int n = GroundCore, edge = 12;
        long x = gx * cell + cell / 2, y = gy * cell + cell / 2;
        cellX = cellY = 0;
        float[] h;
        long left, low;
        PrepareNear();
        if (kind == StartRapid) return RapidSpot(number, gx, gy, out cellX, out cellY);
        if (kind == StartCoast)
        {
            int row = gy * RiverW, sx = seaFar[row + (gx + 1) % RiverW] < 0.5f ? 1 : seaFar[row + (gx + RiverW - 1) % RiverW] < 0.5f ? -1 : 0, sy = sx != 0 ? 0 : seaFar[row + RiverW + gx] < 0.5f ? 1 : -1;
            long landX = x, landY = y, seaX = x + sx * cell, seaY = y + sy * cell;
            for (int cut = 0; cut < 5; cut++) // halving the way from the land to the sea, a tile each time
            {
                long mx = (landX + seaX) / 2, my = (landY + seaY) / 2;
                h = StartTile(mx, my, out left, out low);
                if (h == null) return false;
                int shore = 0, wet = 0;
                bool Shore(int k) => h[k] > threshold && (h[k - 1] <= threshold || h[k + 1] <= threshold || h[k - n] <= threshold || h[k + n] <= threshold);
                for (int j = edge; j < n - edge; j++)
                    for (int i = edge; i < n - edge; i++) { if (h[j * n + i] <= threshold) wet++; else if (Shore(j * n + i)) shore++; }
                if (shore >= 40 && wet >= 400) // some kilometres of shore, and more water than a pond
                {
                    int take = (int)(AdventureRule.Draw(seed, number, StartSpotUse) % (uint)shore);
                    for (int j = edge; j < n - edge; j++)
                        for (int i = edge; i < n - edge; i++)
                            if (Shore(j * n + i) && take-- == 0) { Middle(j * n + i, out cellX, out cellY); return true; }
                }
                if (2 * wet > (n - 2 * edge) * (n - 2 * edge)) { seaX = mx; seaY = my; } else { landX = mx; landY = my; }
            }
            return false;
        }

        h = StartTile(x, y, out left, out low);
        if (h == null) return false;
        int best = -1;
        if (kind == StartSummit)
        {
            double sum = 0.0;
            for (int k = 0; k < h.Length; k++) sum += h[k];
            float least = Mathf.Max(threshold, (float)(sum / h.Length + SummitRises / MetresPerHeight));
            for (int j = edge; j < n - edge; j++)
                for (int i = edge; i < n - edge; i++)
                {
                    int k = j * n + i;
                    if (h[k] <= least || best >= 0 && h[k] <= h[best] || h[k] < h[k - 1] || h[k] < h[k + 1] || h[k] < h[k - n] || h[k] < h[k + n]) continue;
                    bool top = true; // the highest within 460 m, not the side of a higher one
                    for (int b = -edge; b <= edge && top; b++)
                        for (int a = -edge; a <= edge && top; a++) top = h[k + b * n + a] <= h[k];
                    if (top) best = k;
                }
            if (best < 0) return false;
        }
        else if (kind == StartSlope) // its foot: that whose gentlest part climbs the most (Claudio, 2026-12-24: somewhere to try the staff)
        {
            double steadiest = slopeLeast, apart = GroundUnits * WalkMetres / WalkCell;
            for (int d = 0; d < 9; d++)
            {
                int a = d % 3 - 1, b = d / 3 - 1, step = b * n + a;
                if (step == 0) continue;
                double run = apart * (a != 0 && b != 0 ? 1.4142135623730951 : 1.0);
                for (int j = edge; j < n - edge; j++)
                    for (int i = edge; i < n - edge; i++)
                    {
                        int k = j * n + i;
                        if (h[k] <= threshold) continue;
                        double least = SlopeEnough;
                        for (int s = 0; s < SlopeRuns && least > steadiest; s++)
                        {
                            double climbs = ((double)h[k + (s + 1) * step] - h[k + s * step]) * MetresPerHeight / run;
                            least = climbs > SlopeMost ? 0.0 : System.Math.Min(least, climbs);
                        }
                        if (least > steadiest) { steadiest = least; best = k; }
                    }
            }
            if (best < 0) return false;
        }
        else if (kind == StartValley)
        {
            const int side = 10;
            double deepest = ValleySinks / MetresPerHeight;
            foreach ((int a, int b) in new[] { (side, 0), (0, side), (7, 7), (7, -7) })
                for (int j = edge; j < n - edge; j++)
                    for (int i = edge; i < n - edge; i++)
                    {
                        int k = j * n + i, d = b * n + a;
                        if (h[k] <= threshold) continue;
                        double sinks = System.Math.Min(h[k + d], h[k - d]) - h[k];
                        if (sinks > deepest) { deepest = sinks; best = k; }
                    }
            if (best < 0) return false;
        }
        else // a shelter: cells with a roof where one can stand, at the steepest spots
        {
            var tried = new int[ShelterSpots];
            for (int spot = 0; spot < ShelterSpots; spot++)
            {
                best = -1;
                float steepest = 0f;
                for (int j = edge; j < n - edge; j++)
                    for (int i = edge; i < n - edge; i++)
                    {
                        int k = j * n + i;
                        if (h[k] <= threshold) continue;
                        float gx2 = h[k + 1] - h[k - 1], gy2 = h[k + n] - h[k - n], slope = gx2 * gx2 + gy2 * gy2;
                        if (slope <= steepest) continue;
                        bool near = false;
                        for (int t = 0; t < spot; t++) near |= System.Math.Abs(tried[t] % n - i) < 16 && System.Math.Abs(tried[t] / n - j) < 16;
                        if (near) continue;
                        steepest = slope;
                        best = k;
                    }
                // Half the slope of rock over 76 m: closer there are steeper places. Less than that, no rock here.
                if (best < 0 || math.sqrt(steepest) * MetresPerHeight / (2.0 * GroundUnits * WalkMetres / WalkCell) < 0.5 * CellJob.RockSlope) return false;
                tried[spot] = best;
                Middle(best, out long mx, out long my);
                long tx = FloorDiv(mx, WalkN), ty = FloorDiv(my, WalkN), id = CellTileId(tx, ty);
                string key = CellTileKey();
                if (cellTileKey != key) { cellTiles.Clear(); cellTileKey = key; }
                if (!cellTiles.TryGetValue(id, out CellTile tile)) cellTiles[id] = tile = MakeCellTile(tx, ty);
                tile.used = cellTileClock;
                if (tile.roofs == null) continue;
                int roofed = -1, nearest = int.MaxValue;
                for (int c = 0; c < tile.roofs.Length; c++)
                {
                    if (tile.roofs[c] == GroundCell.Sky || tile.types[c] <= CellJob.Shallow || StepRule.Mode(tile.types[c], tile.things != null ? tile.things[c] : CoverRule.None, tile.depths[c], 0.0) != StepRule.Walk) continue;
                    int dx = c % WalkN - WalkN / 2, dy = c / WalkN - WalkN / 2, far = dx * dx + dy * dy;
                    if (far < nearest) { nearest = far; roofed = c; }
                }
                if (roofed < 0) continue;
                cellX = tx * WalkN + roofed % WalkN;
                cellY = ty * WalkN + roofed / WalkN;
                return true;
            }
            return false;
        }
        Middle(best, out cellX, out cellY);
        return true;

        void Middle(int k, out long cx, out long cy)
        {
            cx = FloorDiv((left + k % n) * GroundUnits + GroundUnits / 2, WalkCell);
            cy = FloorDiv((low + k / n) * GroundUnits + GroundUnits / 2, WalkCell);
        }
    }
}
