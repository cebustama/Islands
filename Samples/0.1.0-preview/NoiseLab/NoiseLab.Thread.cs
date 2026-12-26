using System.Collections.Generic;
using UnityEngine;

// PL-14: that it is noticed that it is a story. Asked for by Claudio on 2026-12-24, after playing 0.14.31 («no se nota»), and accepted on 2026-12-26.
// Design: Documentation~/research/2026-12-24-story-threads.md; the trace, Documentation~/planning/exploration/Chained_Places_Seed.md.
//
// - Somebody went this way before, with one want, a turn and an end. Five places are a story; then another begins, with another thread.
// - The thread reads each place; it changes none. Which one, where its turn is and which end it has come out of the seed, the number of the game and
//   that of the story: the same game tells the same. The first story of a game leans to the want that the body feels already (today, the cold).
// - Between two places of a story there are footprints. They lie on the way that the search of the next place finds anyway (NoiseLab.Goal), leant by
//   the thread: the cold keeps to the trees, the thirst to the water, who flees to open ground. They are fresher at each place.
// - Who reaches the end finds what was left there: a stone with an edge, that cuts branches.
// - THE SENTENCES ARE A DRAFT OF THE AGENT (✦ IA) until Claudio says that they are ready (Textos pendientes, islands-hilos-frases).
public partial class NoiseLab
{
    const int ThreadCold = 0, ThreadThirst = 1, ThreadPuma = 2, ThreadHerd = 3, Threads = 4;
    const int ThreadPlaces = 5, ThreadUse = 90000, ThreadLeans = 6; // places of a story; draws (AdventureRule.Draw); how much more the want one feels weighs in the first story
    const double ColdFrom = 8.0, ThirstFrom = 5.0; // °C, the mean of a day there: under it, the cold; over it, the thirst (ours)
    const int SayPlace = 0, SayAgain = 1, SayName = 2;
    const long TrailHerd = -3;                     // whose the signs of a trail are

    static readonly string[] PlaceNamesEs = { "Laguna", "Guanaco muerto", "Huesos secos", "Huesos de varios guanacos", "Huesos gigantes", "Bosteadero", "Parapeto de cazadores", "Fogón viejo", "Apacheta", "Taller de piedra", "Lecho de ramas" }; // as Machines

    static readonly string[][] ThreadEs = // by thread and by machine
    {
        new[]
        {
            "Rodeó el agua. Mojarse, con ese frío, era no llegar.", "No quería la carne. Quería la piel.", "Aquí faltó agua. A quien pasó le faltaba calor.", "Vio cuántos no aguantaron, y siguió andando para no ser uno más.",
            "Esperó entre los huesos a que parara el viento.", "Se llevó bosta seca para quemar. Huele mal y calienta igual.", "No cazaba. Buscaba dónde no diera el viento.", "Encendió fuego en cuanto encontró abrigo.",
            "Dejó una piedra y pidió que no nevara.", "Talló con las manos heladas: se nota en los golpes.", "Durmió bajo el árbol, donde no cae la helada.",
        },
        new[]
        {
            "Por fin agua. Podía quedarse, y no se quedó.", "Donde se caza, se bebe cerca. Eso esperaba.", "Este no llegó al agua. Quien lo vio apretó el paso.", "Había agua, y helada. Se la llevó en trozos.",
            "Bebió junto a los huesos sin preguntar de quién eran.", "Siguió a la manada: ella sabe dónde está el agua.", "Quien lo hizo conocía el agua. Por eso está tan cerca.", "Dormía de día y andaba de noche: así dura más el agua.",
            "Dejó una piedra. Agua no tenía para dejar.", "Buscaba un filo para cavar donde la tierra estuviera húmeda.", "Se acostó a la sombra y esperó el rocío.",
        },
        new[]
        {
            "Se quedó mientras cantaron las ranas. Cuando callaron, se fue.", "La vio y cambió de rumbo.", "Casi se alegró: a este no lo mató el puma.", "Por una noche, el puma dejó de ser lo peor.",
            "Pensó en qué podía matar a algo así.", "Donde hay manada hay aviso. Si corren ellos, corre.", "Pasó la noche con las piedras a la espalda.", "El fuego no era para calentarse.",
            "Desde aquí se ve el camino andado. Miró hacia atrás un buen rato.", "Talló de espaldas a una roca, sin dejar de mirar.", "Durmió poco: las hojas casi no están aplastadas.",
        },
        new[]
        {
            "Esperó a que bebieran, y bebió después.", "Contó uno menos.", "A este no lo encontró a tiempo.", "Llegó un invierno tarde.",
            "Se preguntó si estos también iban en manada.", "Se sentó lejos y los contó.", "Desde que vio esto, iba delante de ellos haciendo ruido.", "Hizo un fuego pequeño, para no espantarlos.",
            "Puso una piedra por cada uno que seguía.", "Quería un filo para abrirles paso entre las ramas, no para cazarlos.", "Durmió cerca de ellos, sin que lo supieran.",
        },
    };
    static readonly string[] ThreadAgainEs = { "Otra parada igual. El frío no le daba tregua.", "Otra parada igual. Seguía racionando.", "Otra parada igual. Seguía mirando atrás.", "Otra parada igual. La manada tampoco cambiaba de camino." };
    static readonly string[] ThreadTurnEs = { "Se quedaba en cada abrigo más de lo necesario. Esperaba a alguien.", "Casi no bebía. El agua era para otra persona.", "En todo este tiempo no atacó. Quizá no le perseguía.", "Nunca cazó. Los seguía para que no les pasara nada." };
    static readonly string[][] ThreadEndEs = // two of each
    {
        new[] { "Aquí dejó de esperar. O llegaron.", "Aquí ya no tuvo que esperar. Siguieron juntos." },
        new[] { "Hasta aquí trajo el agua. A tiempo o tarde, no se sabe.", "Aquí bebió, por fin. El agua ya había llegado." },
        new[] { "Aquí dejó de mirar atrás.", "Aquí se volvió a mirarlo. Lo que pasó después no dejó huella." },
        new[] { "Aquí dejaron de huir al oírle llegar.", "Aquí la manada siguió sin esperarle. Y siguió detrás." },
    };

    // Where a story is. All of it from the draws and the kinds of the places found.
    struct Thread
    {
        public int story, thread, step, turnAt, end, seen; // step: places told; turnAt: 2 or 3, the third or the fourth; seen: a bit for each kind
        public bool again;                                 // «Otra parada igual» has been said

        // fits: a bit for each thread that the ground allows; last: the one just told, −1 = none; feels: the one the body feels already, −1 = none.
        public static Thread Begin(int seed, int game, int story, int fits, int last, int feels)
        {
            uint Of(int use) => AdventureRule.Draw(seed, game, ThreadUse + 8 * story + use);
            if ((fits & ~(last < 0 ? 0 : 1 << last)) != 0 && last >= 0) fits &= ~(1 << last);
            if (fits == 0) fits = 1 << ThreadThirst;
            uint all = 0;
            uint Weight(int t) => (fits >> t & 1) == 0 ? 0u : story == 0 && t == feels ? (uint)ThreadLeans : 1u;
            for (int t = 0; t < Threads; t++) all += Weight(t);
            uint at = Of(0) % all;
            int thread = 0;
            while (at >= Weight(thread)) at -= Weight(thread++);
            return new Thread { story = story, thread = thread, turnAt = 2 + (int)(Of(1) % 2u), end = (int)(Of(2) % 2u) };
        }

        // The next place is of this kind: what is said of it.
        public string Tells(int machine, bool leaves)
        {
            int says = (seen >> machine & 1) == 0 ? SayPlace : again ? SayName : SayAgain;
            if (says == SayAgain) again = true;
            seen |= 1 << machine;
            string note = $"{ThreadNote}{thread} {step + 1} {machine} {says} {(step == turnAt ? 1 : 0)} {(step == ThreadPlaces - 1 ? end : -1)} {(leaves ? 1 : 0)}";
            step++;
            return note;
        }

        public bool Over => step >= ThreadPlaces;
    }

    const string ThreadNote = "of who went by: ";
    Thread thread;
    int storiesTold;
    bool storyHard;                                // the last leg climbed or waded much: a rest is better next
    int leanTo = -1;                               // the thread that leans the way that GoalWay looks for, −1 = none
    int trailSigns;

    static string ThreadSays(string note)
    {
        if (!note.StartsWith(ThreadNote)) return null;
        string[] by = note.Substring(ThreadNote.Length).Split(' ');
        var n = new int[7];
        if (by.Length != n.Length) return null;
        for (int i = 0; i < n.Length; i++) if (!int.TryParse(by[i], out n[i])) return null;
        if (n[0] < 0 || n[0] >= Threads || n[2] < 0 || n[2] >= PlaceNamesEs.Length) return null;
        return $"{n[1]} · {PlaceNamesEs[n[2]]}." + (n[3] == SayPlace ? " " + ThreadEs[n[0]][n[2]] : n[3] == SayAgain ? " " + ThreadAgainEs[n[0]] : "")
            + (n[4] == 1 ? " " + ThreadTurnEs[n[0]] : "") + (n[5] >= 0 ? " " + ThreadEndEs[n[0]][n[5]] : "") + (n[6] == 1 ? " Dejó una piedra con filo." : "");
    }

    // The next story begins from where one stands: by the place and the season, not by how the body is or what the hour is.
    void ThreadBegins(int story, int last)
    {
        long keepX = ViewX, keepY = ViewY, x = WalkX, y = WalkY, tx = FloorDiv(x, WalkN), ty = FloorDiv(y, WalkN);
        CellTile t = StoryTile(tx, ty);
        double warm = Celsius(t.temp[(y - ty * WalkN) * WalkN + x - tx * WalkN]);
        SetView(keepX, keepY);
        double day = warm;
        if (seasons > 0f && RiversAvailable) { EnsureSeaDistance(); day += seasons * SeasonRule.Air(LatitudeHere, SeaKm(x * WalkCell, y * WalkCell), yearDay); }
        int fits = (day < ColdFrom ? 1 << ThreadCold : 0) | (day >= ThirstFrom ? 1 << ThreadThirst : 0) | (warm < HerdWarmest ? 1 << ThreadPuma | 1 << ThreadHerd : 0);
        thread = Thread.Begin(seed, adventureNo, story, fits, last, day < ColdFrom ? ThreadCold : -1);
        if (TraceBegin("thread", WalkerCell)) { TraceAdd("story", story); TraceAdd("is", thread.thread); TraceAdd("day", day); TraceEnd(); }
    }

    // One has found the place that was looked for.
    string ThreadTells(Place p)
    {
        bool leaves = thread.step == ThreadPlaces - 1 && !hasEdge && LeaveEdge(p);
        string note = thread.Tells(p.machine, leaves);
        if (TraceBegin("told", WalkerCell)) { TraceAdd("says", note); TraceEnd(); }
        if (thread.Over) { storiesTold++; ThreadBegins(thread.story + 1, thread.thread); }
        return note;
    }

    // ---- The trace

    static readonly int[] TrailEvery = { 3, 5, 8 };                // cells from one footprint to the next, by the difficulty (D-LINK-2: with gaps, wider the harder)
    static readonly double[] TrailHours = { 9.0, 9.0, 7.0, 5.0, 3.0 }; // since they went by, by the places told: one is nearer each time

    // Hundredths of what a cell costs to who goes with that thread. Never under 100: the search counts on it.
    static int LeanOf(int to, CellTile t, int c)
    {
        byte thing = t.things != null ? t.things[c] : CoverRule.None, type = t.types[c];
        switch (to)
        {
            case ThreadCold: return IsTree(thing) || type == CellJob.Forest || t.roofs != null && t.roofs[c] != GroundCell.Sky ? 100 : 150;
            case ThreadThirst:
            {
                int i = c % WalkN, j = c / WalkN;
                bool Wet(int a, int b) => i + a >= 0 && j + b >= 0 && i + a < WalkN && j + b < WalkN && t.types[(j + b) * WalkN + i + a] <= CellJob.Shallow;
                return Wet(5, 0) || Wet(-5, 0) || Wet(0, 5) || Wet(0, -5) || type == CellJob.Marsh || type == CellJob.Mud ? type > CellJob.Shallow ? 100 : 160 : 140; // beside it, not in it
            }
            case ThreadPuma: return thing == CoverRule.None && type != CellJob.Forest ? 100 : 160;
            case ThreadHerd: return type == CellJob.Grass || type == CellJob.Scrub ? 100 : 130;
            default: return 100;
        }
    }

    // One leg of each story, the third, goes without arrow nor circle, if there is a trail to go by (accepted by Claudio on 2026-12-26). They come back
    // to who has strayed from it, and stay.
    const int BlindLeg = 2, BlindSigns = 12, BlindStrays = 25; // places told; signs at least; cells from the way
    bool strayed;
    bool ByTrail => storyOn && goalSet && !strayed && battery == null && thread.step == BlindLeg && trailSigns >= BlindSigns;

    void TrailStrays()
    {
        if (!ByTrail) return;
        for (int p = 0; p + 1 < goalPath.Count; p += 2)
            if (System.Math.Abs(EastOf(goalPath[p], WalkX)) <= BlindStrays && System.Math.Abs(WalkY - goalPath[p + 1]) <= BlindStrays) return;
        if (InStoryArea) return;
        strayed = true;
        walkNote = noticeSaid = "you have lost the trail";
        noticeAt = Time.unscaledTime;
        bigDirty = true;
    }

    // Along the way just found, from the place told to the next one. On rock and gravel, that keep no footprint, a few stones set one on another, as the
    // apachetas of the Andes; in water, nothing. After a gap, the first cell that takes one.
    void LayTrail()
    {
        trailSigns = 0;
        strayed = false;
        int cells = goalPath.Count / 2, every = TrailEvery[Mathf.Clamp(animalKeen, 0, TrailEvery.Length - 1)], next = 2;
        double hours = TrailHours[Mathf.Clamp(thread.step, 0, TrailHours.Length - 1)];
        for (int p = 2; p < cells - 2; p++)
        {
            if (p < next) continue;
            long x = goalPath[2 * p], y = goalPath[2 * p + 1];
            int dx = System.Math.Sign(goalPath[2 * p + 2] - goalPath[2 * p - 2]), dy = System.Math.Sign(goalPath[2 * p + 3] - goalPath[2 * p - 1]);
            bool piled = false;
            int aside = (int)(PlaceDraw(storyTile, 3950 + p) >> 8 & 3u) - 1; // -1 to 2 cells to a side, those piled
            if (!Puts(x - aside * dy, y + aside * dx, Cairn, hours) && !Puts(x, y, Shoe, hours)) continue;
            uint d = PlaceDraw(storyTile, 3950 + p);
            next = p + (piled ? 2 * every + 2 + (int)(d % (uint)(every + 3)) : every + (int)(d % 3u) - 1); // stones are seen from farther, and nobody piles them at each step: under half as many, and not evenly (Claudio, 2026-12-26)
            if (thread.thread == ThreadPuma) Puts(x - 2 * dy, y + 2 * dx, Paw, hours - 1.0); // behind, all the time
            else if (thread.thread == ThreadHerd) { Puts(x - 2 * dy, y + 2 * dx, Print, hours + 0.3); Puts(x + 3 * dy + dx, y - 3 * dx + dy, Print, hours + 0.3); }

            bool Puts(long px, long py, byte kind, double ago)
            {
                long tx = FloorDiv(px, WalkN), ty = FloorDiv(py, WalkN), key = CellKey(px, py);
                if (!cellTiles.TryGetValue(CellTileId(tx, ty), out CellTile t)) return false;
                int c = (int)((py - ty * WalkN) * WalkN + px - tx * WalkN);
                byte type = t.types[c];
                bool hard = PrintLasts(type) <= 6.0 * 3600.0;
                if (kind == Cairn && !hard) return false;
                if (hard && kind == Shoe) kind = Cairn;
                if (type <= CellJob.Shallow || hard && kind != Cairn || StepRule.Mode(type, t.things != null ? t.things[c] : CoverRule.None, t.depths[c], 0.0) != StepRule.Walk) return false;
                if (signs.TryGetValue(key, out Sign s) && s.kind != Print) return kind >= Shoe && s.kind >= Shoe;
                signs[key] = new Sign { x = px, y = py, kind = kind, dx = dx, dy = dy, herd = TrailHerd, when = walkWorld - 3600.0 * ago };
                trailSigns++;
                piled |= kind == Cairn;
                return true;
            }
        }
        viewStale = bigDirty = true;
    }

    // Two soles, the left one ahead: a person's, in the gold of the story.
    static readonly string[] CairnMark = { ".#.", "...", "##.", "...", "###" };
    static readonly Color32 ShoeColour = new Color32(0xFF, 0xDC, 0x78, 255);
    static void Shoes(Color32[] pixels, int wide, double cx, double cy, double dx, double dy, double block, float a)
    {
        double length = System.Math.Max(2.4, 0.26 * block), width = System.Math.Max(1.2, 0.13 * block);
        int reach = (int)(0.75 * block) + 4;
        for (int y = -reach; y <= reach; y++)
            for (int x = -reach; x <= reach; x++)
            {
                double along = x * dx + y * dy, off = -x * dy + y * dx, near = 9.0;
                for (int foot = -1; foot <= 1; foot += 2)
                {
                    double u = (along - foot * 0.75 * length) / length, v = (off - foot * 1.35 * width) / (width * (u > 0.0 ? 1.0 : 0.75)); // the heel, narrower
                    near = System.Math.Min(near, u * u + v * v);
                }
                if (near <= 1.0) Dot(pixels, wide, (int)cx + x, (int)cy + y, ShoeColour, a);
                else if (near <= 2.1) Dot(pixels, wide, (int)cx + x, (int)cy + y, SignDark, 0.55f * a);
            }
    }

    // ---- What was left at the end: a stone with an edge. With it, a bush or a tree gives a branch, each one once

    bool hasEdge { get => has[Edge] > 0; set => has[Edge] = value ? 1 : 0; }
    bool edgeLies;
    long edgeX, edgeY;
    static readonly string[] EdgeMark = { "..#", ".##", "###", "##.", "#.." };

    bool LeaveEdge(Place p)
    {
        for (int c = 0; c < 8; c++)
        {
            Way(c, out int dx, out int dy);
            long x = p.x + dx, y = p.y + dy;
            if (!FootAt(x, y, out Foot f) || ModeOf(f) != StepRule.Walk || f.type <= CellJob.Shallow || LiesAt(x, y) != NoItem || placeMarks.ContainsKey(CellKey(x, y))) continue;
            edgeX = x;
            edgeY = y;
            return edgeLies = true;
        }
        return false;
    }

    void TakeEdge()
    {
        if (bigDirty || BodyStops) return;
        hasEdge = true;
        edgeLies = false;
        if (rightHand == NoItem && !RockInHands) rightHand = Edge; // at hand from the first (Claudio, 2026-12-26)
        walkNote = noticeSaid = "a stone with an edge";
        noticeAt = Time.unscaledTime;
        if (TraceBegin("take", WalkerCell)) { TraceAdd("is", "edge"); TraceEnd(); }
        bigDirty = true;
    }

    void DrawEdge(Color32[] pixels, int wide)
    {
        if (!edgeLies) return;
        int block = wide / shownAcross, unit = FarOn ? 2 : Mathf.Max(1, block / 8);
        long i = EastOf(closeX / WalkCell + shownI, edgeX), j = edgeY - closeY / WalkCell - shownJ;
        if (i >= 0 && j >= 0 && i < shownAcross && j < shownAcross) Mark(pixels, wide, (int)i * block + block / 2, (int)j * block + block / 2 - 2 * unit, EdgeMark, unit, GoalGold);
    }

    // What has branches beside one, and still has them.
    bool BranchesNear(out long x, out long y)
    {
        x = y = 0;
        if (!hasEdge) return false;
        for (int c = 0; c < 9; c++)
        {
            x = WalkX + c % 3 - 1;
            y = WalkY + c / 3 - 1;
            if (FootAt(x, y, out Foot f) && (HasBranches(f) || IsTree(f.thing)) && !itemsTaken.Contains(CellKey(x, y)) && LiesAt(x, y) == NoItem) return true;
        }
        return false;
    }

    // ---- Of Run all tests: ten thousand stories told, twice

    string ThreadCheck()
    {
        const int all = 10000;
        int again = 0, turns = 0, ends = 0, differ = 0, same = 0, cold = 0, unsaid = 0;
        var by = new int[Threads];
        int last = -1;
        for (int s = 0; s < all; s++)
        {
            string once = Tell(s, last, true, out int thread), twice = Tell(s, last, false, out _);
            if (once != twice) differ++;
            if (thread == last) same++;
            by[thread]++;
            last = thread;
            if (Thread.Begin(seed, s, 0, 0xF, -1, ThreadCold).thread == ThreadCold) cold++;
        }
        return $"\nthreads: {all} stories of {ThreadPlaces} places told twice, {differ} differ; {again} with a sentence twice, {all - turns} without a turn, {all - ends} without an end, {unsaid} without Spanish, {same} with the thread of the one before; by thread {string.Join(", ", by)}; the first story of a cold start is that of the cold in {100.0 * cold / all:0} %";

        string Tell(int s, int before, bool counts, out int which)
        {
            Thread t = Thread.Begin(seed, s / 8, 1 + s % 8, 0xF, before, -1);
            which = t.thread;
            var said = new HashSet<string>();
            string told = "";
            bool twice = false;
            while (!t.Over)
            {
                string note = t.Tells((int)(AdventureRule.Draw(seed, s, ThreadUse - 100 + t.step) % (uint)Machines.Length), false), es = ThreadSays(note);
                told += note;
                if (!counts) continue;
                if (es == null) { unsaid++; continue; }
                string[] n = note.Substring(ThreadNote.Length).Split(' ');
                if (n[3] != "2" && !said.Add(n[3] == "1" ? "again" : n[2])) twice = true;
                if (n[4] == "1" && es.Contains(ThreadTurnEs[which])) turns++;
                if (n[5] != "-1" && es.Contains(ThreadEndEs[which][int.Parse(n[5])])) ends++;
            }
            if (twice) again++;
            return told;
        }
    }
}
