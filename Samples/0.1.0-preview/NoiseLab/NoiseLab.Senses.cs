using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

// PL-14: what who walks sees, on the picture. Decided by Claudio on 2026-12-23: what is not seen goes dark; one's own noise and smell with a
// switch, and by themselves for some seconds when they give one away; in a game, only one's own senses.
//
// - The dark: a cell seen now is as it was; one seen in the last steps goes dark little by little; then two shades, seen some time and never.
//   Only drawn: the cells, the way a tap finds and the numbers are the same.
// - An animal is drawn only while it is seen for sure. Heard, or lost, it is a ring with a question mark as wide as the doubt.
// - Over a seen one: a question mark when it suspects, an exclamation mark when it knows; over that, a dot for each sense that told it: yellow sight,
//   blue hearing, orange smell.
// - Views are kept by the place where they were looked from: making the picture again (the map, a slider) adds none.
public partial class NoiseLab
{
    bool sensesOn = true, showNoise, showSmell;  // the dark; one's own noise and smell always drawn
    float darkness = 0.5f, remembers = 4f;       // of what was never seen; steps that what was seen takes to go dark
    const float SeenBefore = 0.6f;               // of the dark, over what was seen some time
    const double OwnShows = 4.0;                 // s of the animals' clock
    double ownNoise = -1.0, ownSmell = -1.0;     // until when each one shows by itself

    sealed class View { public long x, y, x0, y0; public int across; public byte[] seen; }
    readonly List<View> views = new List<View>(); // the last is the one from here
    readonly Dictionary<long, byte[]> everSeen = new Dictionary<long, byte[]>(); // of each tile, a byte per cell
    float[] viewShade;                           // of the window; null = nothing is dark
    float viewMs;
    bool lookedRound;                            // standing for a moment, one looks around: no time goes by

    static readonly Color32 HearBlue = new Color32(0x5A, 0xB4, 0xFF, 255), SmellOrange = new Color32(0xFF, 0x9A, 0x3C, 255), SeeYellow = new Color32(0xFF, 0xE0, 0x6A, 255), SignDark = new Color32(14, 12, 10, 255);
    static readonly Color32 GuanacoColour = new Color32(0xE2, 0x9A, 0x54, 255);
    const ulong GuanacoGlyph = 0x0203027EFE444444UL, SneakGlyph = 0x000000183C7E2400UL, SitGlyph = 0x00181830383E7E00UL; // facing east; who walks, bent down, and sitting
    static readonly string[] AskMark = { "###", "..#", ".#.", "...", ".#." }, KnowMark = { ".#.", ".#.", ".#.", "...", ".#." }, StunMark = { "#.#", ".#.", "#.#", "...", "..." };

    void ForgetViews()
    {
        views.Clear();
        everSeen.Clear();
        viewShade = null;
        lookedRound = false;
    }

    bool SensesShown => sensesOn && WalkOn && !heatShown && darkness > 0f;

    // With each window, once it is lit.
    void MakeView(bool burst)
    {
        viewShade = null;
        if (!SensesShown || !WalkWindowReady || bigHeights == null || animalsHeld) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        byte[] seen = ViewFrom(burst);
        int n = walkAcross;
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        View last = views.Count > 0 ? views[views.Count - 1] : null;
        if (last == null || last.x != WalkX || last.y != WalkY)
        {
            views.Add(last = new View { x = WalkX, y = WalkY });
            while (views.Count > 13) views.RemoveAt(0);
        }
        last.x0 = x0;
        last.y0 = y0;
        last.across = n;
        last.seen = seen;
        viewShade = new float[n * n];
        int steps = Mathf.RoundToInt(remembers);
        long tileX = long.MinValue, tileY = 0;
        byte[] ever = null;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                long x = x0 + i, y = y0 + j, tx = FloorDiv(x, WalkN), ty = FloorDiv(y, WalkN);
                if (tx != tileX || ty != tileY)
                {
                    tileX = tx;
                    tileY = ty;
                    long id = CellTileId(tx, ty);
                    if (!everSeen.TryGetValue(id, out ever)) everSeen[id] = ever = new byte[WalkN * WalkN];
                }
                int c = (int)((y - ty * WalkN) * WalkN + x - tx * WalkN);
                if (seen[k] != 0) { ever[c] = 1; continue; }
                float dark = ever[c] != 0 ? SeenBefore * darkness : darkness;
                for (int ago = 1; ago <= steps && ago < views.Count; ago++)
                {
                    View v = views[views.Count - 1 - ago];
                    long vi = EastOf(v.x0, x), vj = y - v.y0;
                    if (vi < 0 || vj < 0 || vi >= v.across || vj >= v.across || v.seen[vj * v.across + vi] == 0) continue;
                    dark *= ago / (steps + 1f);
                    break;
                }
                viewShade[k] = dark;
            }
        viewMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    byte[] ViewFrom(bool burst)
    {
        int n = walkAcross;
        var lets = new float[n * n];
        var high = new float[n * n];
        for (int k = 0; k < lets.Length; k++)
        {
            lets[k] = (float)SenseRule.Lets(cellTypes[k], cellThings != null ? cellThings[k] : CoverRule.None);
            high[k] = (float)(bigHeights[k] * MetresPerHeight);
        }
        using NativeArray<float> l = In(lets), h = In(high), f = In(fireLit != null && fireLit.Length == n * n ? fireLit : new float[n * n]);
        using NativeArray<byte> seen = Out<byte>(n * n);
        Rows(new ViewJob
        {
            lets = l, height = h, lit = f, seen = seen, n = n, x = (int)(WalkX - closeX / WalkCell), y = (int)(WalkY - closeY / WalkCell), metres = WalkMetres,
            eye = sitting || gait == SenseRule.Sneak ? 0.9 : Species.Person.eye, sight = Species.Person.sight, field = Species.Person.field, light = SenseRule.Light(SunHere.z, MoonLight),
            faceX = faceX, faceY = faceY, still = gaitNow == SenseRule.Still || lookedRound
        }, n, burst);
        return seen.ToArray();
    }

    // Update: a moment after the last step one looks around. The picture only.
    void LookRound()
    {
        if (!SensesShown || battery != null || walkGoing || lookedRound || gaitNow == SenseRule.Still || bigPicture == null || Time.unscaledTime < stillSince + 0.35f) return;
        lookedRound = true;
        bigDirty = true;
    }

    // ---- On the picture, under the signs of the body and of the goal

    void DrawDark(Color32[] pixels, int wide)
    {
        int n = walkAcross;
        if (!WalkOn || !WalkWindowReady || viewShade == null || viewShade.Length != n * n) return;
        using NativeArray<Color32> p = In(pixels);
        using NativeArray<float> s = In(viewShade);
        Rows(new DarkJob { pixels = p, shade = s, across = n, block = wide / n }, wide, useBurst);
        p.CopyTo(pixels);
    }

    void DrawSenses(Color32[] pixels, int wide)
    {
        if (!WalkOn || !WalkWindowReady) return;
        int n = shownAcross, block = wide / n; // NoiseLab.Near
        if (!animalsOn || heatShown || AdventureOver && !hunting) return;
        DrawSigns(pixels, wide); // NoiseLab.Tracks
        DrawItems(pixels, wide); // NoiseLab.Items
        if (cleanDraw) return; // NoiseLab.Film
        if (!AdventureOver && !((looked != null || pinned != null || battery != null) && DrawInsight(pixels, wide))) // NoiseLab.Insight: those of one animal instead
        {
            if (showNoise || gaitTold || animalClock < ownNoise) DrawNoise(pixels, wide);
            if (showSmell || animalClock < ownSmell) DrawSmell(pixels, wide);
        }
        if (throwing && !AdventureOver) DrawStoneReach(pixels, wide);
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        foreach (Animal a in animals)
        {
            if (a.yours.sure < SenseRule.Hint) continue;
            if (Shown(a))
            {
                long i = EastOf(x0, a.x), j = a.y - y0;
                if (i < 0 || j < 0 || i >= n || j >= n || Slides) continue; // in a game they are drawn over it: NoiseLab.Slide
                int cx = (int)i * block + block / 2, cy = (int)j * block + block / 2, dot = Mathf.Max(Mathf.Max(1, wide / 256), block / GlyphSize);
                Glyph(pixels, wide, cx, cy, GuanacoGlyph, a.faceX < 0, dot, GuanacoColour);
                string[] mark = MarkOf(a);
                if (mark != null) Mark(pixels, wide, cx, cy + 9 * dot, mark, dot, a.does == Stunned ? HearBlue : SeeYellow);
                if (mark == KnowMark || mark == AskMark)
                    for (int s = 0, at = cx - 4 * dot; s < 3; s++, at += 4 * dot)
                        if ((a.ofYou.with >> s & 1) != 0) Pip(pixels, wide, at, cy + 16 * dot, dot, s == 0 ? SeeYellow : s == 1 ? HearBlue : SmellOrange);
                continue;
            }
            long bi = EastOf(x0, a.yours.x), bj = a.yours.y - y0;
            if (bi < 0 || bj < 0 || bi >= n || bj >= n) continue;
            float fades = Mathf.Clamp01((float)a.yours.sure / 60f);
            int mx = (int)bi * block + block / 2, my = (int)bj * block + block / 2, unit = Mathf.Max(1, wide / 256);
            Color32 colour = a.yours.by == SenseRule.Hears ? HearBlue : SeeYellow;
            Ring(pixels, wide, mx, my, (System.Math.Max(1.0, a.yours.doubt) + 0.5) * block, 1.5 * unit, colour, 0.8f * fades);
            Mark(pixels, wide, mx, my - 2 * unit, AskMark, unit, colour);
        }
        DrawOutside(pixels, wide); // NoiseLab.Near
    }

    static string[] MarkOf(Animal a) => a.does == Stunned ? StunMark : a.ofYou.sure >= SenseRule.Sure ? KnowMark : a.ofYou.sure >= SenseRule.Hint ? AskMark : null;
    bool Shown(Animal a) => a.yours.looks && a.yours.sure >= SenseRule.Sure;

    // Where a guanaco would hear one from: each cell with its wind and its river. Its edge. Of the last steps, or standing, of the next one; and
    // when the gait has just been chosen, of all three, the chosen one the strongest.
    void DrawNoise(Color32[] pixels, int wide)
    {
        if (!FootAt(WalkX, WalkY, out Foot me)) return;
        byte mode = ModeOf(me), mine = GoesAs(mode, gaitTold || gaitNow == SenseRule.Still ? gait : gaitNow);
        double steps = SenseRule.Loud(me.type, me.thing), calm = SenseRule.Calm(System.Math.Sqrt(windX * windX + windY * windY));
        void Of(byte how, float a)
        {
            double loud = steps * SenseRule.Sounds(how);
            Border(pixels, wide, HearBlue, a, (dx, dy, k) => SenseRule.Hearing(Species.Guanaco, loud, calm, riverLoud != null && riverLoud.Length == walkMode.Length ? riverLoud[k] : 0.0, 0.0) > WalkMetres * System.Math.Sqrt(dx * dx + dy * dy));
        }
        if (gaitTold) for (byte how = SenseRule.Sneak; how <= SenseRule.Run; how++) if (how != mine) Of(how, 0.35f);
        Of(mine, 0.85f);
    }

    void DrawSmell(Color32[] pixels, int wide) =>
        Border(pixels, wide, SmellOrange, 0.75f, (dx, dy, k) => SenseRule.Smell(Species.Guanaco, dx * WalkMetres, dy * WalkMetres, windX, windY) > WalkMetres * System.Math.Sqrt(dx * dx + dy * dy));

    // inside: cells from who walks, and the cell of the window. Where it goes on past the picture, dashes along the picture's own edge.
    void Border(Color32[] pixels, int wide, Color32 colour, float a, System.Func<int, int, int, bool> inside)
    {
        int n = shownAcross, block = wide / n, walker = WalkerCell, line = Mathf.Max(1, wide / 256), dash = wide / 64;
        if (walker < 0) return;
        int wi = walker % walkAcross - shownI, wj = walker / walkAcross - shownJ;
        var on = new bool[n * n];
        for (int k = 0; k < on.Length; k++) on[k] = inside(k % n - wi, k / n - wj, Mathf.Clamp(k / n + shownJ, 0, walkAcross - 1) * walkAcross + Mathf.Clamp(k % n + shownI, 0, walkAcross - 1)); // NoiseLab.Far: past the window, as at its edge
        for (int k = 0; k < on.Length; k++)
        {
            if (!on[k]) continue;
            int i = k % n, j = k / n;
            for (int side = 0; side < 4; side++)
            {
                int ni = i + (side == 0 ? 1 : side == 1 ? -1 : 0), nj = j + (side == 2 ? 1 : side == 3 ? -1 : 0);
                bool past = ni < 0 || nj < 0 || ni >= n || nj >= n;
                if (!past && on[nj * n + ni]) continue;
                for (int r = 0; r < block; r++)
                    for (int e = 0; e < line; e++)
                    {
                        int px = i * block + (side == 0 ? block - 1 - e : side == 1 ? e : r), py = j * block + (side == 2 ? block - 1 - e : side == 3 ? e : r);
                        if (past && ((side < 2 ? py : px) / dash & 1) != 0) continue;
                        pixels[py * wide + px] = Color32.Lerp(pixels[py * wide + px], colour, a);
                    }
            }
        }
    }

    static void Dot(Color32[] pixels, int wide, int x, int y, Color32 c, float a)
    {
        if (x >= 0 && y >= 0 && x < wide && y < wide) pixels[y * wide + x] = Color32.Lerp(pixels[y * wide + x], c, a);
    }

    // A sign of 8 × 8 with a dark rim, its middle at (cx, cy).
    static void Glyph(Color32[] pixels, int wide, int cx, int cy, ulong sign, bool turned, int dot, Color32 colour)
    {
        for (int pass = 0; pass < 2; pass++)
            for (int r = 0; r < GlyphSize; r++)
                for (int b = 0; b < GlyphSize; b++)
                {
                    if (((sign >> (8 * (GlyphSize - 1 - r))) >> (turned ? b : GlyphSize - 1 - b) & 1UL) == 0UL) continue;
                    int x = cx + (b - 4) * dot, y = cy + (3 - r) * dot, rim = pass == 0 ? Mathf.Max(1, dot / 2 + 1) : 0;
                    for (int v = -rim; v < dot + rim; v++) for (int u = -rim; u < dot + rim; u++) Dot(pixels, wide, x + u, y + v, pass == 0 ? SignDark : colour, 1f);
                }
    }

    static void Mark(Color32[] pixels, int wide, int cx, int low, string[] mark, int dot, Color32 colour, float a = 1f)
    {
        for (int pass = 0; pass < 2; pass++)
            for (int r = 0; r < mark.Length; r++)
                for (int b = 0; b < 3; b++)
                {
                    if (mark[r][b] != '#') continue;
                    int x = cx + (b - 1) * dot - dot / 2, y = low + (mark.Length - 1 - r) * dot, rim = pass == 0 ? Mathf.Max(1, dot / 2) : 0;
                    for (int v = -rim; v < dot + rim; v++) for (int u = -rim; u < dot + rim; u++) Dot(pixels, wide, x + u, y + v, pass == 0 ? SignDark : colour, a);
                }
    }

    // A dot of 2 × 2 with a dark rim.
    static void Pip(Color32[] pixels, int wide, int cx, int cy, int dot, Color32 colour)
    {
        int rim = Mathf.Max(1, dot / 2);
        for (int v = -dot - rim; v < dot + rim; v++) for (int u = -dot - rim; u < dot + rim; u++) Dot(pixels, wide, cx + u, cy + v, u < -dot || v < -dot || u >= dot || v >= dot ? SignDark : colour, 1f);
    }

    static void Ring(Color32[] pixels, int wide, int cx, int cy, double radius, double thick, Color32 colour, float a)
    {
        int reach = (int)(radius + thick) + 1;
        for (int y = -reach; y <= reach; y++)
            for (int x = -reach; x <= reach; x++)
            {
                double off = System.Math.Abs(System.Math.Sqrt(x * x + y * y) - radius);
                if (off <= 0.5 * thick) Dot(pixels, wide, cx + x, cy + y, colour, a);
                else if (off <= 0.5 * thick + 1.0) Dot(pixels, wide, cx + x, cy + y, SignDark, 0.5f * a);
            }
    }

    // ---- The controls, in the panel of the tools

    void SenseControls()
    {
        GUILayout.BeginHorizontal();
        bool on = HeightButton(animalsOn, "Animals", "Guanacos, in herds, where there is grass and it is not too warm. They live by your steps: they see, hear and smell you, call to the others and run.");
        if (on != animalsOn) { animalsOn = on; ClearAnimals(); bigDirty = true; }
        on = HeightButton(sensesOn, "Dark", "What you do not see goes dark: behind you as you walk, past bamboo, trunks and rises of the ground, and far off at night.");
        if (on != sensesOn) { sensesOn = on; bigDirty = true; }
        on = HeightButton(showNoise, "My noise", "Draws all the time from where a guanaco would hear your steps (blue; dashes = farther than the picture). Off: only for some seconds when they give you away, and when you choose how to go.");
        if (on != showNoise) { showNoise = on; bigDirty = true; }
        on = HeightButton(showSmell, "My smell", "Draws all the time from where a guanaco would smell you (orange). Off: only for some seconds when it gives you away.");
        if (on != showSmell) { showSmell = on; bigDirty = true; }
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button(new GUIContent("Gait: " + SenseRule.GaitNames[gait], "Sneaking takes twice as long, is a third as loud and hides you among bushes. Running is twice as fast, three times as loud, and nobody runs for long."), GUILayout.MinWidth(70f), GUILayout.MaxWidth(130f), GUILayout.Height(30f))) NextGait();
        on = HeightButton(torchOn, "Torch", "Lights 12 m around you. At night it lets you see, and be seen as if by day. It gives no heat. In an adventure each takes a stick and burns for 40 minutes of the world.");
        if (on != torchOn) SetTorch(on);
        if (GUILayout.Button(new GUIContent(throwing ? "Throw: tap it" : $"Stone: {stones}", "Throw a stone at an animal: the next tap on the picture says where. It stuns if the animal does not know of you, or from under 6 m; from 10 to 20 m it may miss; never one that runs."), GUILayout.MinWidth(70f), GUILayout.MaxWidth(130f), GUILayout.Height(30f))) { throwing = !throwing && stones > 0; bigDirty = true; }
        if (GUILayout.Button(new GUIContent(hunting ? "Hunt: on" : "Hunt: off", "The next adventure has no goal but a herd near you: hit a guanaco with a stone, and touch it."), GUILayout.MinWidth(70f), GUILayout.MaxWidth(100f), GUILayout.Height(30f))) hunting = !hunting;
        if (GUILayout.Button(new GUIContent("They: " + HardNames[animalKeen], "How soon guanacos are sure of you, how far off they run and how long a stone stuns them for: gentle, normal or hard. A game takes it from its difficulty."), GUILayout.MinWidth(70f), GUILayout.MaxWidth(130f), GUILayout.Height(30f))) animalKeen = (animalKeen + 1) % HardNames.Length;
        GUILayout.EndHorizontal();
        if (sensesOn)
        {
            float was = darkness + 100f * remembers;
            darkness = R2(Slider("Darkness", darkness, 0f, 1f, "0.00", "How dark what you have never seen is. What you saw some time ago, six tenths of it. 0 = all of the ground is seen, as before."));
            remembers = Slider("Remembers", remembers, 0f, 12f, "0", "How many steps what you saw takes to go dark. Of the ground only, not of the animals.", 1f);
            if (was != darkness + 100f * remembers) bigDirty = true;
        }
    }

    void NextGait()
    {
        gait = gait == SenseRule.Run || RockInHands && gait == SenseRule.Walk ? SenseRule.Sneak : (byte)(gait + 1);
        gaitTold = true; // NoiseLab.Near
        TraceSay("gait", WalkerCell, "is", SenseRule.GaitNames[gait]);
        bigDirty = true;
    }

    // At the foot of the window, with the tools: how one goes, and the nearest one that is known of.
    string SenseLine()
    {
        if (!animalsOn || !heightText) return null;
        Animal near = Nearest(a => a.yours.sure >= SenseRule.Hint || battery != null);
        string you = SenseRule.GaitNames[gait] + (torchOn ? TorchBurns ? $", torch {torchLeft / 60.0:0} min" : ", torch" : "") + $", {stones} stones" + (has[Stick] > 0 ? $", {has[Stick]} sticks" : "") + (has[Muck] > 0 ? $", {has[Muck]} dung" : "");
        if (near == null) return animals.Count == 0 && !torchOn && gait == SenseRule.Walk ? null : you;
        return $"{you} · guanaco {MetresTo(near.x, near.y):0} m {ToThe(EastOf(WalkX, near.x), near.y - WalkY)}, {DoesNames[near.does]}, knows of you {near.ofYou.sure:0}" + (near.ofYou.sure > 0.0 && near.ofYou.by != 0 ? $" by {SenseNames[near.ofYou.by]}" : "") + $", you of it {near.yours.sure:0}";
    }

    Animal Nearest(System.Predicate<Animal> which)
    {
        Animal best = null;
        foreach (Animal a in animals) if (OnGround(a.x, a.y) && which(a) && (best == null || MetresTo(a.x, a.y) < MetresTo(best.x, best.y))) best = a;
        return best;
    }

    string SenseSummary()
    {
        int seen = 0;
        View v = views.Count > 0 ? views[views.Count - 1] : null;
        if (v != null) foreach (byte b in v.seen) seen += b;
        return v == null ? "view: not made" : $"view: {seen} of {v.seen.Length} cells seen, light {SenseRule.Light(SunHere.z, MoonLight):0.00}, {viewMs:0.00} ms";
    }
}
