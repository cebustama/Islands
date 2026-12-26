using System.Collections.Generic;
using UnityEngine;

// PL-14: the hands of the hunt. Asked for by Claudio on 2026-12-23, after playing 0.14.27: a closer view, a cross to go cell by cell, how
// far the stone and one's own noise reach, and each sense with its switch.
//
// - Closer: the window is the same 64 cells, with its animals, heat and ways; only what is drawn is the middle of it, two or four times
//   as large. The signs (the goal, the body, the edges) are drawn after that, so none is cut off. Of a game or a battery; never in the tools.
// - shownI, shownJ, shownAcross: which cells are drawn. Kept from when the picture was made, so that a tap and what is drawn over it agree
//   with the picture on the screen. All that goes from the screen to a cell passes through CellAt.
// - What one knows of and is not drawn has a point on the edge: only what a wider window would have shown too.
// - The cross: a step for each tap, taken in Update as those of the keys are; held, it goes on that way (Claudio, 2026-12-23) till the finger is
//   lifted, something notices one or is noticed, the way is shut, the body complains or deep water begins. Sliding to another arrow turns.
// - After a stone that hits: how long the animal is stunned for, and how long one takes to it, sneaking, walking and running.
public partial class NoiseLab
{
    const string HandsKey = "NoiseLab.hands"; // of this device: closer, the cross, and the three senses

    int walkNear = 1;                         // 1, 2 or 4 times as large; 0 = half, with twice the ground (NoiseLab.Far)
    int Near => GameOn || battery != null ? System.Math.Max(1, walkNear) : 1;
    int shownI, shownJ, shownAcross = 64;
    Color32[] nearPixels;
    int FingerCells => FarOn ? 4 : 2 / Near;              // a finger is no finer

    // How the game draws the ground: with signs, or in plain colours (Claudio, 2026-12-24), or with
    // signs for all but the ground, which goes in plain colours (the same day, after 0.14.33: less noise). Only the picture: the grid is the same. The first of the ways to draw it (planning/exploration/NoiseLab_Views_Catalog.md).
    const int ViewSigns = 0, ViewPlain = 1, ViewMixed = 2, ViewSteep = 3; // the last, since 0.14.37: NoiseLab.Relief
    const float MixedGround = 0.62f; // how light the ground is, of its colour: what stands on it is at 0.55
    static readonly string[] ViewNamesEs = { "Signos", "Colores", "Mixta", "Relieve" };
    bool ReliefView => groundView == ViewSteep && (GameOn || battery != null);
    bool MixedView => groundView == ViewMixed && (GameOn || battery != null) || ReliefView;
    int groundView = ViewMixed;               // since 0.14.35 (Claudio, 2026-12-24: «me gusta mucho»)
    int GameGlyphs => groundView == ViewPlain ? 0 : 1;

    bool crossOn, crossAsked, crossHeld;
    float crossDue;                           // when the next step of a held one is
    double crossDanger;                       // of the body, at the last step of it
    const float CrossWaits = 0.3f;            // s from the first step to those that follow by themselves
    int crossX, crossY;
    readonly Texture2D[] crossArrows = new Texture2D[9];

    bool gaitTold;                            // the gait has just been chosen: until the next step, how far each one is heard

    void ReadHands()
    {
        string[] by = PlayerPrefs.GetString(HandsKey, "").Split(';');
        bool kept = by.Length >= 5 && by.Length <= 7; // the sixth, since 0.14.30: how the ground is drawn; the seventh, since 0.14.31: the data
        walkNear = kept && by[0] == "2" ? 2 : kept && by[0] == "4" ? 4 : kept && by[0] == "0" ? 0 : 1;
        crossOn = kept ? by[1] == "1" : Application.isMobilePlatform;
        sensesOn = !kept || by[2] == "1";
        showNoise = kept && by[3] == "1";
        showSmell = kept && by[4] == "1";
        groundView = by.Length < 6 ? ViewMixed : by[5] == "1" ? ViewPlain : by[5] == "2" ? ViewMixed : by[5] == "3" ? ViewSteep : ViewSigns;
        dataOn = by.Length == 7 && by[6] == "1";
    }

    void WriteHands()
    {
        string One(bool on) => on ? "1" : "0";
        string text = string.Join(";", walkNear.ToString(Inv), One(crossOn), One(sensesOn), One(showNoise), One(showSmell), groundView.ToString(Inv), One(dataOn));
        if (GameOn) cellGlyphs = GameGlyphs;
        PlayerPrefs.SetString(HandsKey, text);
        PlayerPrefs.Save();
        TraceSay("hands", WalkerCell, "are", text);
        bigDirty = true;
    }

    // ---- Closer

    // The middle of the picture, larger, in its place; with one's own cell in it also by a pole.
    void Nearer(Color32[] pixels, int wide)
    {
        if (FarOn && farGround != null) { Farther(pixels, wide); return; } // NoiseLab.Far
        shownAcross = walkAcross / Near;
        shownI = Mathf.Clamp((int)(WalkX - closeX / WalkCell) - shownAcross / 2, 0, walkAcross - shownAcross);
        shownJ = Mathf.Clamp((int)(WalkY - closeY / WalkCell) - shownAcross / 2, 0, walkAcross - shownAcross);
        int by = walkAcross / shownAcross, part = wide / by, block = wide / walkAcross;
        if (by == 1) return;
        if (nearPixels == null || nearPixels.Length != part * part) nearPixels = new Color32[part * part];
        for (int y = 0; y < part; y++) System.Array.Copy(pixels, (shownJ * block + y) * wide + shownI * block, nearPixels, y * part, part);
        for (int y = 0; y < part; y++)
        {
            int row = y * by * wide;
            for (int x = 0, p = row; x < part; x++)
            {
                Color32 c = nearPixels[y * part + x];
                for (int b = 0; b < by; b++) pixels[p++] = c;
            }
            for (int r = 1; r < by; r++) System.Array.Copy(pixels, row, pixels, row + r * wide, wide);
        }
    }

    // From shares of the picture's width, from its lower left corner, to a cell of the world.
    void CellAt(float fx, float fy, out long x, out long y)
    {
        x = closeX / WalkCell + shownI + Mathf.Clamp((int)(fx * shownAcross), 0, shownAcross - 1);
        y = closeY / WalkCell + shownJ + Mathf.Clamp((int)(fy * shownAcross), 0, shownAcross - 1);
    }

    // The nearest of each herd that one knows of and is not in the picture: a point on its edge, with its mark if one of them knows.
    void DrawOutside(Color32[] pixels, int wide)
    {
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        var herds = new Dictionary<long, (double far, double dx, double dy, Color32 colour, string[] mark)>();
        foreach (Animal a in animals)
        {
            if (a.yours.sure < SenseRule.Hint) continue;
            bool shown = Shown(a);
            long x = shown ? a.x : a.yours.x, y = shown ? a.y : a.yours.y, i = EastOf(x0, x), j = y - y0;
            if (i >= 0 && j >= 0 && i < shownAcross && j < shownAcross) continue;
            double dx = EastOf(WalkX, x), dy = y - WalkY, far = System.Math.Sqrt(dx * dx + dy * dy);
            string[] mark = !shown ? AskMark : a.does != Stunned && a.ofYou.sure >= SenseRule.Sure ? KnowMark : null;
            bool has = herds.TryGetValue(a.herd, out var was);
            if (has && was.mark == KnowMark) mark = KnowMark;
            if (has && was.far <= far) herds[a.herd] = (was.far, was.dx, was.dy, was.colour, mark == KnowMark ? KnowMark : was.mark);
            else herds[a.herd] = (far, dx, dy, shown ? GuanacoColour : a.yours.by == SenseRule.Hears ? HearBlue : SeeYellow, mark);
        }
        double block = wide / (double)shownAcross, wx = (EastOf(x0, WalkX) + 0.5) * block, wy = (WalkY - y0 + 0.5) * block, size = wide / 64.0, side = 1.5 * size;
        foreach (var h in herds.Values)
        {
            if (h.far <= 0.0) continue;
            double dx = h.dx / h.far, dy = h.dy / h.far;
            double run = System.Math.Min(dx > 0.0 ? (wide - side - wx) / dx : dx < 0.0 ? (side - wx) / dx : 1e9, dy > 0.0 ? (wide - side - wy) / dy : dy < 0.0 ? (side - wy) / dy : 1e9);
            Chevron(pixels, wide, wx + run * dx, wy + run * dy, dx, dy, size, h.colour, SignDark);
            int unit = Mathf.Max(1, wide / 256);
            if (h.mark != null) Mark(pixels, wide, (int)(wx + (run - 2.6 * size) * dx), (int)(wy + (run - 2.6 * size) * dy) - 2 * unit, h.mark, unit, h.mark == KnowMark ? SeeYellow : h.colour);
        }
    }

    // A point with a notch behind it, towards (dx, dy), of length 1.
    static void Chevron(Color32[] pixels, int wide, double cx, double cy, double dx, double dy, double size, Color32 colour, Color32 dark, float a = 1f)
    {
        int reach = (int)(1.5 * size) + 2;
        for (int y = -reach; y <= reach; y++)
            for (int x = -reach; x <= reach; x++)
            {
                double along = x * dx + y * dy, off = System.Math.Abs(-x * dy + y * dx);
                bool In(double more) => along <= size + more && off <= 0.62 * (size - along) + more && along >= -0.8 * size + 0.55 * (size - off) - more;
                if (In(0.0)) Dot(pixels, wide, (int)cx + x, (int)cy + y, colour, a);
                else if (In(1.5)) Dot(pixels, wide, (int)cx + x, (int)cy + y, dark, 0.6f * a);
            }
    }

    // ---- How far

    void DrawStoneReach(Color32[] pixels, int wide)
    {
        Border(pixels, wide, Color.white, 0.4f, (dx, dy, k) => WalkMetres * System.Math.Sqrt(dx * dx + dy * dy) <= Items[held].far);
        Border(pixels, wide, Color.white, 0.85f, (dx, dy, k) => WalkMetres * System.Math.Sqrt(dx * dx + dy * dy) <= Items[held].reach);
        Border(pixels, wide, GoalGold, 0.9f, (dx, dy, k) => WalkMetres * System.Math.Sqrt(dx * dx + dy * dy) < Items[held].sure);
    }

    // In water nobody runs, and swimming there is one way.
    static byte GoesAs(byte mode, byte how) => mode == StepRule.Swim || mode == StepRule.Wade && how == SenseRule.Run ? SenseRule.Walk : how;

    // Metres from which a guanaco beside one would hear the next step, going so.
    double HeardFrom(byte how)
    {
        if (!FootAt(WalkX, WalkY, out Foot me)) return 0.0;
        return SenseRule.Hearing(Species.Guanaco, SenseRule.Loud(me.type, me.thing) * SenseRule.Sounds(GoesAs(ModeOf(me), how)), SenseRule.Calm(System.Math.Sqrt(windX * windX + windY * windY)), RiverAt(WalkX, WalkY), 0.0);
    }

    string NoiseSays() => $"Aquí un guanaco te oye a {HeardFrom(SenseRule.Sneak):0} m en sigilo, a {HeardFrom(SenseRule.Walk):0} andando y a {HeardFrom(SenseRule.Run):0} corriendo.";

    // ---- The one that is stunned

    (int steps, double clock, byte gait) stunKey = (-1, 0.0, 0);
    string stunSaid = "";
    bool stunRun;                             // running one gets there in time, and as one goes, not

    // Looked for again only when one or the time has moved: it is a way over the window.
    string StunSays()
    {
        var key = (walkSteps, animalClock, gait);
        if (key == stunKey) return stunSaid;
        stunKey = key;
        stunSaid = "";
        stunRun = false;
        Animal a = Nearest(b => b.stunned > 0.0 && !b.touched);
        if (a == null || AdventureOver) return stunSaid;
        string left = $"Aturdido {Num(a.stunned, "0.#")} s más";
        if (!SecondsTo(a, out double sneaks, out double walks, out double runs)) return stunSaid = left + ".";
        double mine = gait == SenseRule.Sneak ? sneaks : gait == SenseRule.Run ? runs : walks;
        if (mine <= a.stunned) return stunSaid = $"{left}: a este paso llegas en {Num(mine, "0.#")} s.";
        stunRun = gait != SenseRule.Run && runs <= a.stunned;
        string slow = gait == SenseRule.Run ? "" : $"{(gait == SenseRule.Sneak ? "en sigilo" : "andando")} tardas {Num(mine, "0.#")} s; ";
        return stunSaid = $"{left}: {slow}" + (stunRun ? $"corre y llegas en {Num(runs, "0.#")} s." : $"ni corriendo llegas ({Num(runs, "0.#")} s).");
    }

    // By the quickest way walking, till one is beside it. False: no way there within the window.
    bool SecondsTo(Animal a, out double sneaks, out double walks, out double runs)
    {
        sneaks = walks = runs = 0.0;
        if (!WalkWindowReady || bigDirty) return false;
        long i = EastOf(closeX / WalkCell, a.x), j = a.y - closeY / WalkCell;
        if (i < 0 || j < 0 || i >= walkAcross || j >= walkAcross) return false;
        long keepX = walkToX, keepY = walkToY;
        string keepNote = walkNote;
        var keepPath = new List<long>(walkPath);
        walkToX = closeX / WalkCell + i;
        walkToY = a.y;
        WalkPlan(out _, out _);
        walkToX = keepX;
        walkToY = keepY;
        walkNote = keepNote;
        walkPath.Clear();
        walkPath.AddRange(keepPath);
        int to = (int)(j * walkAcross + i);
        if (planCost[to] == int.MaxValue || planFrom[to] < 0) return false;
        for (int k = planFrom[to]; planFrom[k] >= 0; k = planFrom[k])
        {
            int ms = WalkMs(planFrom[k], k, out byte mode);
            sneaks += SenseRule.Paced(ms, mode, SenseRule.Sneak) / 1000.0;
            walks += ms / 1000.0;
            runs += SenseRule.Paced(ms, mode, SenseRule.Run) / 1000.0;
        }
        return true;
    }

    // ---- The cross

    // Update, before all that goes by itself. True = a step was taken, or waits for the last one to be drawn.
    bool CrossStep()
    {
        if (!crossAsked && !crossHeld) return false;
        if (!GameOn || !WalkOn || bigPicture == null || AdventureOver || !Application.isFocused && !Application.isEditor) { crossAsked = crossHeld = false; return false; }
        if (bigDirty || dirty || recordWant || !WalkWindowReady) return true;
        bool goesOn = !crossAsked;
        if (goesOn && Time.unscaledTime < crossDue) return true;
        crossAsked = false;
        DropGoal("the cross");
        if (goesOn && DeepAhead()) { crossHeld = false; walkNote = noticeSaid = "deep water ahead"; noticeAt = Time.unscaledTime; return true; }
        if (TraceBegin("cross", WalkerCell)) { TraceAdd("to", ToThe(crossX, crossY)); TraceAdd("held", goesOn ? 1 : 0); TraceEnd(); }
        bool waits = crossX == 0 && crossY == 0, stepped = waits ? WaitTurn() : WalkOneStep(crossX, crossY);
        crossDue = Time.unscaledTime + (goesOn ? 1f / (gait == SenseRule.Sneak ? 6f : gait == SenseRule.Run ? 12f : 9f) : CrossWaits);
        BodyFeeling(WalkerCell, out double danger);
        if (!stepped || walkNote != "" || BodyStops || goesOn && danger >= 0.3 && crossDanger < 0.3) crossHeld = false;
        crossDanger = danger;
        return stepped;
    }

    // A second in the same place, as Esperar gives them.
    bool WaitTurn()
    {
        if (BodyStops || !WalkWindowReady) return false;
        stillSince = Time.unscaledTime;
        Rest(0, "waiting");
        IdleTick(WalkerCell, 1.0); // NoiseLab.Drift
        return true;
    }

    // From where one stands to where one would have to swim.
    bool DeepAhead()
    {
        int k = WalkerCell, i = k % walkAcross + crossX, j = k / walkAcross + crossY;
        return k >= 0 && walkMode[k] != StepRule.Swim && i >= 0 && j >= 0 && i < walkAcross && j < walkAcross && walkMode[j * walkAcross + i] == StepRule.Swim;
    }

    const float CrossWide = 48f, CrossHigh = 44f, CrossGap = 4f;
    const float CrossTall = 3f * CrossHigh + 2f * CrossGap, CrossAcross = 3f * CrossWide + 2f * CrossGap;

    // Eight ways, and in the middle a turn without going.
    void DrawCross(float x, float y, bool can)
    {
        Event e = Event.current;
        if (e.rawType == EventType.MouseUp || !can) crossHeld = false;
        for (int c = 0; c < 9; c++)
        {
            int dx = c % 3 - 1, dy = 1 - c / 3;
            var at = new Rect(x + c % 3 * (CrossWide + CrossGap), y + c / 3 * (CrossHigh + CrossGap), CrossWide, CrossHigh);
            bool on = crossHeld && crossX == dx && crossY == dy;
            if (can && at.Contains(e.mousePosition) && (e.type == EventType.MouseDown || e.type == EventType.MouseDrag && crossHeld && !on))
            {
                crossX = dx;
                crossY = dy;
                crossAsked = crossHeld = true;
                e.Use();
            }
            GameButton(at, "", on, can);
            if (Event.current.type != EventType.Repaint) continue;
            crossArrows[c] ??= CrossArrow(dx, dy);
            GUI.DrawTexture(new Rect(at.center.x - 11f, at.center.y - 11f, 22f, 22f), crossArrows[c], ScaleMode.StretchToFill, true, 0f, SlipsBy(dx, dy) ? new Color(SlipRed.r, SlipRed.g, SlipRed.b, can ? 1f : 0.4f) : new Color(1f, 1f, 1f, can ? 0.9f : 0.3f), 0f, 0f); // red: that way one slips
        }
    }

    static Texture2D CrossArrow(int dx, int dy)
    {
        const int n = 64;
        var pixels = new Color32[n * n];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 0);
        double length = System.Math.Max(1.0, System.Math.Sqrt(dx * dx + dy * dy)), ux = dx / length, uy = dy / length, size = 0.42 * n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                double px = x + 0.5 - 0.5 * n, py = y + 0.5 - 0.5 * n, along = px * ux + py * uy, off = System.Math.Abs(-px * uy + py * ux);
                double inside = System.Math.Min(0.62 * (size - along) - off, along + 0.8 * size - 0.55 * (size - off)); // as Chevron, with a soft edge
                if (dx == 0 && dy == 0) inside = 0.16 * n - System.Math.Sqrt(px * px + py * py); // a dot
                pixels[y * n + x].a = (byte)(255.0 * System.Math.Min(1.0, System.Math.Max(0.0, inside + 0.5)));
            }
        var arrow = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
        arrow.SetPixels32(pixels);
        arrow.Apply();
        return arrow;
    }
}
