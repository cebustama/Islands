using System.Collections.Generic;
using UnityEngine;

// PL-14: what one can do with what is at hand, and a fire that burns who stands on it. Asked for by Claudio on 2026-12-24, after playing 0.14.33.
// His words and the design: Documentation~/research/2026-12-24-feedback-0.14.33.md.
//
// - Mirar, pressed again, is Interactuar. Since 0.14.35 it is as Mirar (Claudio, after playing it: not a list): what is within reach is marked, a tap
//   chooses one, and only then a small box beside it says what can be done with it. The ground too: gravel gives its stones only so.
// - A fire asks how much of each fuel to put on, and says how long it would last. When it is about to go out, a chip offers it by itself.
// - Near a fire, the words under the picture say how long it has left.
// - On a fire one burns by one's own seconds, not by those of the world, or a step would be a minute of it. A way planned goes round it.
public partial class NoiseLab
{
    const byte PanelAct = 5;
    const double FireOffers = 1200.0;            // s of flame left under which the chip offers to feed it
    float fireTells = 6f;                        // metres from which a fire tells what it has left

    readonly int[] fuel = new int[Items.Length]; // chosen, of each thing that burns
    static double FeedsOf(int kind) => kind == Stick ? 1.0 : kind == Muck ? DungFeeds : 0.0;
    double FuelChosen { get { double all = 0.0; for (int i = 0; i < fuel.Length; i++) all += fuel[i] * FeedsOf(i); return all; } }

    // How many more of a kind fit in it, over what is chosen.
    int FuelFits(Campfire f, int kind) => System.Math.Min(has[kind] - fuel[kind], (int)System.Math.Floor((FireHolds - f.Wood - FuelChosen) / FeedsOf(kind) + 1e-6));

    // A thing within reach, on its cell: what can be done with it. deeds: null = a fire, that has its own box. faint: the ground.
    sealed class Target
    {
        public long x, y;
        public string[] mark;
        public Color32 colour;
        public string name, says;
        public Campfire fire;
        public bool faint;
        public readonly List<(string does, bool can, bool stays, System.Action go)> deeds = new List<(string, bool, bool, System.Action)>();
    }

    bool acting;                                 // the second Mirar: a tap chooses with what
    long actX, actY;                             // the cell chosen, of the box that is open

    // All that one can use from here, the nearest first of each kind; a cell may have more than one.
    List<Target> ActsHere()
    {
        var acts = new List<Target>();
        if (!WalkWindowReady || WalkerCell < 0 || AdventureOver || bigDirty && bigPicture == null) return acts;
        Target Add(long x, long y, string[] mark, Color32 colour, string name, string says) { var t = new Target { x = x, y = y, mark = mark, colour = colour, name = name, says = says }; acts.Add(t); return t; }
        foreach (Campfire f in campfires) if (System.Math.Abs(EastOf(WalkX, f.x)) <= 2 && System.Math.Abs(f.y - WalkY) <= 2) Add(f.x, f.y, FireMark, TorchColour, "Fogata", "").fire = f;
        if (StrikeHere() is Animal a) Add(a.x, a.y, ItemMarks[StrikesWith], ItemColours[StrikesWith], "Un guanaco", $"Golpeas con: {Items[StrikesWith].es.ToLowerInvariant()}.").deeds.Add(("Golpear", true, false, Strike));
        if (!TorchBurns) return acts;
        if (FloaterNear() is Floater w) Picks(Add((long)System.Math.Floor(w.x), (long)System.Math.Floor(w.y), StickMark, StickColour, "Un palo que baja con el río", ""), Stick, true);
        if (RockInHands) // NoiseLab.Roll
        {
            byte what = Carries;
            Target rock = Add(WalkX, WalkY, ItemMarks[what], ItemColours[what], what == Rock ? "La roca que cargas" : "Los huesos que cargas", $"Pesa{(what == Rock ? "" : "n")} {Items[what].kilos:0} kg: vas despacio, y sin palo ni antorcha." + (what == Rock ? "" : " Si los arrojas, se rompen."));
            rock.deeds.Add(("Arrojar", true, false, () => { acting = false; Arm(true); }));
            rock.deeds.Add(("Dejar", true, false, () => Leave(what)));
        }
        if (edgeLies && System.Math.Abs(EastOf(WalkX, edgeX)) <= 1 && System.Math.Abs(edgeY - WalkY) <= 1) Add(edgeX, edgeY, EdgeMark, GoalGold, "Una piedra con filo", "Alguien la talló. Corta ramas.").deeds.Add(("Tomar", true, false, TakeEdge)); // NoiseLab.Thread
        if (BranchesNear(out long bx, out long by)) Add(bx, by, BranchMark, SignLeaf, "Ramas", WeighsEs(Stick) + ".").deeds.Add(("Cortar", FitsBag(Stick), false, () => TakeFrom(bx, by, Stick, false)));
        for (int c = 0; c < 9; c++)
        {
            int at = (c + 4) % 9; // one's own cell first
            long x = WalkX + at % 3 - 1, y = WalkY + at / 3 - 1;
            byte kind = LiesAt(x, y);
            if (kind != NoItem) Picks(Add(x, y, ItemMarks[kind], ItemColours[kind], Capital(Items[kind].some), ""), kind, false);
            else if (FootAt(x, y, out Foot under) && StonyAt(under)) { Target t = Add(x, y, StoneMark, StoneColour, under.type == CellJob.Gravel ? "Grava" : "El lecho del río", "Aquí las piedras no se acaban."); t.faint = true; Picks(t, Stone, true); }
            if (kind != Rock && !RockInHands && RocksOf(x, y, out bool huge)) // what looks like a rock is one: NoiseLab.Roll
            {
                Target t = Add(x, y, RockMark, RockColour, huge ? "Una roca enorme" : "Rocas", huge ? "Pesa toneladas: no se mueve." : "");
                if (!huge) Picks(t, Rock, true);
            }
            if (HearthAt(x, y) && FireNear() == null) Add(x, y, FireMark, TorchColour, "Un fogón viejo", $"Bastan {HearthTakes} palos (tienes {has[Stick]}), y arde hora y media.").deeds.Add(("Encender", has[Stick] >= HearthTakes, false, LightFire));
            else if (!HearthAt(x, y) && PlaceEs(x, y) is string story && story != "") Add(x, y, BoneMark, BoneColour, "Lo que ves aquí", Capital(story) + ".").deeds.AddRange(Lifts(x, y));
        }
        return acts;

        IEnumerable<(string, bool, bool, System.Action)> Lifts(long x, long y) // whole bones of a guanaco, and not what is fresh nor a giant's
        {
            if (!RockInHands && placeMarks.TryGetValue(CellKey(x, y), out var at) && at.what == OldBones) yield return ("Levantar", FitsBag(Ribs), false, () => LiftBones(x, y));
        }

        void Picks(Target t, byte kind, bool endless)
        {
            t.says = (t.says == "" ? "" : t.says + " ") + WeighsEs(kind) + ".";
            t.deeds.Add((kind == Rock ? "Levantar" : "Recoger", FitsBag(kind), endless && kind == Stone, () => TakeFrom(t.x, t.y, kind, endless)));
        }
    }

    // The box, on the thing of that cell.
    void ActOn(long x, long y)
    {
        System.Array.Clear(fuel, 0, fuel.Length);
        actX = x;
        actY = y;
        foreach (Campfire f in campfires)
            if (EastOf(f.x, x) == 0 && f.y == y) { if (FuelFits(f, Stick) > 0) fuel[Stick] = 1; else if (FuelFits(f, Muck) > 0) fuel[Muck] = 1; }
        OpenPanel(PanelAct); // NoiseLab.Equip
    }

    // The chip of a fire that goes out.
    void OpenAct() { if (FireNear() is Campfire f) ActOn(f.x, f.y); }

    // A tap, while acting: on the nearest thing to the finger, that may be off by some cells.
    void ActAt(float fx, float fy)
    {
        double tx = fx * shownAcross + shownI, ty = fy * shownAcross + shownJ, best = System.Math.Max(1.5, 0.07 * shownAcross);
        Target near = null;
        foreach (Target t in ActsHere())
        {
            double dx = EastOf(closeX / WalkCell, t.x) + 0.5 - tx, dy = t.y - closeY / WalkCell + 0.5 - ty, far = System.Math.Sqrt(dx * dx + dy * dy) + (t.faint ? 0.6 : 0.0); // a thing before the ground
            if (far >= best) continue;
            best = far;
            near = t;
        }
        if (near != null) { ActOn(near.x, near.y); return; }
        walkNote = noticeSaid = "nothing at hand";
        noticeAt = Time.unscaledTime;
    }

    Vector2 ActPoint(Rect r, long x, long y)
    {
        float unit = r.width / shownAcross;
        return new Vector2(r.x + (EastOf(closeX / WalkCell, x) - shownI + 0.5f) * unit, r.yMax - (y - closeY / WalkCell - shownJ + 0.5f) * unit);
    }

    // What can be chosen: four corners about it; on the ground, a dot.
    void DrawTargets(Rect r)
    {
        if (!acting || panel != PanelNone || AdventureOver || Event.current.type != EventType.Repaint) return;
        float unit = r.width / shownAcross, half = 0.5f * Mathf.Max(13f, unit + 5f), arm = 0.34f * half, beat = 0.75f + 0.25f * Mathf.Sin(4f * Time.unscaledTime);
        foreach (Target t in ActsHere())
        {
            Vector2 p = ActPoint(r, t.x, t.y);
            if (!r.Contains(p)) continue;
            Color ink = t.fire != null ? (Color)TorchColour : GameGold;
            if (t.faint) { DrawRect(new Rect(p.x - 1.5f, p.y - 1.5f, 3f, 3f), new Color(ink.r, ink.g, ink.b, 0.8f)); continue; }
            for (int c = 0; c < 4; c++)
            {
                float sx = (c & 1) == 0 ? -1f : 1f, sy = (c & 2) == 0 ? -1f : 1f, x = p.x + sx * half, y = p.y + sy * half;
                var flat = Rect.MinMaxRect(Mathf.Min(x, x - sx * arm), y - 0.75f, Mathf.Max(x, x - sx * arm), y + 0.75f);
                var up = Rect.MinMaxRect(x - 0.75f, Mathf.Min(y, y - sy * arm), x + 0.75f, Mathf.Max(y, y - sy * arm));
                DrawRect(new Rect(flat.x - 1f, flat.y - 1f, flat.width + 2f, flat.height + 2f), new Color(0f, 0f, 0f, 0.5f));
                DrawRect(new Rect(up.x - 1f, up.y - 1f, up.width + 2f, up.height + 2f), new Color(0f, 0f, 0f, 0.5f));
                DrawRect(flat, new Color(ink.r, ink.g, ink.b, beat));
                DrawRect(up, new Color(ink.r, ink.g, ink.b, beat));
            }
        }
    }

    // Small, beside the thing and never over it; the rest of the picture stays as it is.
    void DrawAct(Rect r, bool alive)
    {
        const float pad = 8f, row = 36f, gap = 6f, high = 32f;
        List<Target> here = ActsHere();
        here.RemoveAll(t => EastOf(t.x, actX) != 0 || t.y != actY);
        if (here.Count == 0) { if (!bigDirty) ClosePanel(); return; }
        float wide = Mathf.Min(248f, r.width - 16f), inner = wide - 2f * pad, tall = pad;
        foreach (Target t in here) tall += Tall(t);
        Vector2 at = ActPoint(r, actX, actY);
        float away = 0.5f * Mathf.Max(13f, r.width / shownAcross) + 8f;
        bool over = at.y - away - tall >= r.y;
        var box = new Rect(Mathf.Clamp(at.x - 0.5f * wide, r.x + 4f, r.xMax - wide - 4f), over ? at.y - away - tall : Mathf.Min(at.y + away, r.yMax + 40f - tall), wide, tall);
        DrawRect(box, new Color(GameInk.r, GameInk.g, GameInk.b, 0.9f));
        Outline(box, here[0].fire != null ? new Color(TorchColour.r / 255f, TorchColour.g / 255f, TorchColour.b / 255f, 0.55f) : GameLine);
        float x = box.x + pad, y = box.y + pad;
        foreach (Target t in here) if (t.fire != null ? Fire(t.fire) : Thing(t)) return;
        PanelEnds(r, box);

        int Fuels() { int many = 0; for (int kind = 0; kind < fuel.Length; kind++) if (FeedsOf(kind) > 0.0 && has[kind] > 0) many++; return many; }
        float Says(string text, float across) => gameSays2.CalcHeight(new GUIContent(text), across);
        float Tall(Target t)
        {
            if (t.fire != null) return 34f + Fuels() * row + 34f + high + pad;
            return Mathf.Max(28f, 17f + Says(t.says, inner - 34f)) + gap + (t.deeds.Count > 0 ? high + gap : 0f) + 2f;
        }

        bool Thing(Target t)
        {
            Picture(t.mark, t.colour, new Rect(x, y + 1f, 26f, 26f));
            Tell(new Rect(x + 34f, y, inner - 34f, 17f), t.name, gameSays2, Color.white);
            float words = Says(t.says, inner - 34f);
            bool shut = t.deeds.Count > 0 && !t.deeds[0].can;
            Tell(new Rect(x + 34f, y + 16f, inner - 34f, words + 2f), t.says, gameSays2, shut ? NoRed : new Color(1f, 1f, 1f, 0.7f));
            y += Mathf.Max(28f, 17f + words) + gap;
            if (t.deeds.Count == 0) { y += 2f; return false; }
            float each = (inner - gap * (t.deeds.Count - 1)) / t.deeds.Count;
            for (int d = 0; d < t.deeds.Count; d++)
            {
                var (does, can, stays, go) = t.deeds[d];
                var on = new Rect(x + d * (each + gap), y, each, high);
                if (!can) { ShutButton(on, does); continue; }
                if (!GameButton(on, does, false, alive && !bigDirty, false, true)) continue;
                if (!stays) ClosePanel();
                go();
                return true;
            }
            y += high + gap + 2f;
            return false;
        }

        bool Fire(Campfire f)
        {
            Picture(FireMark, TorchColour, new Rect(x, y + 2f, 26f, 26f));
            Tell(new Rect(x + 34f, y, inner - 34f, 34f), FireLeftEs(f), gameSays2, FireLight);
            y += 34f;
            for (byte kind = 0; kind < fuel.Length; kind++)
            {
                if (FeedsOf(kind) <= 0.0 || has[kind] == 0) continue;
                Icon(new Rect(x + 1f, y + 4f, 24f, 24f), kind, 1f);
                Tell(new Rect(x + 34f, y + 8f, 80f, 18f), $"{Items[kind].es} ({has[kind]})", gameSays2, Color.white);
                float right = x + inner;
                if (GameButton(new Rect(right - 108f, y, 34f, high), "−", false, alive && fuel[kind] > 0)) fuel[kind]--;
                Tell(new Rect(right - 74f, y, 40f, high), fuel[kind].ToString(Inv), gameText, fuel[kind] > 0 ? Color.white : new Color(1f, 1f, 1f, 0.5f));
                if (GameButton(new Rect(right - 34f, y, 34f, high), "+", false, alive && FuelFits(f, kind) > 0)) fuel[kind]++;
                y += row;
            }
            double chosen = FuelChosen, lasts = Loaded(f, chosen);
            bool night = SunHere.z < 0.0, dawn = night && lasts >= 3600.0 * HoursToSunrise(), full = chosen <= 0.0 && f.Wood > FireHolds - DungFeeds;
            Tell(new Rect(x, y, inner, 32f), Fuels() == 0 ? "No llevas nada para echarle." : full ? "No cabe más leña." : chosen <= 0.0 ? "Elige cuánto echar." : $"Aguantará {Hours(lasts)}, con las brasas{(night ? dawn ? ": llega al amanecer" : ": no llega al amanecer" : "")}.", gameSays2, new Color(1f, 1f, 1f, 0.8f));
            y += 34f;
            float half = (inner - gap) / 2f;
            if (GameButton(new Rect(x, y, half, high), "Avivar", chosen > 0.0, alive && chosen > 0.0, false, true)) { ClosePanel(); FeedChosen(f); return true; }
            if (GameButton(new Rect(x + half + gap, y, half, high), "Descansar", false, alive, false, true)) { OpenPanel(PanelRest); return true; } // NoiseLab.Rest
            y += high + pad;
            return false;
        }

        void Picture(string[] mark, Color32 colour, Rect to)
        {
            if (Event.current.type == EventType.Repaint) GUI.DrawTexture(to, Sprite(0UL, false, mark, colour), ScaleMode.StretchToFill, true, 0f, Color.white, 0f, 0f);
        }
    }

    // One that cannot be: there, in red, so that one sees why (Claudio, 2026-12-24).
    static readonly Color NoRed = new Color(1f, 0.45f, 0.4f), FireLight = new Color(1f, 0.69f, 0.25f);
    const string FireInk = "FFB040";
    void ShutButton(Rect r, string text)
    {
        DrawRect(r, new Color(0.45f, 0.08f, 0.06f, 0.55f));
        Outline(r, new Color(NoRed.r, NoRed.g, NoRed.b, 0.8f));
        Tell(r, text, gameSmall, NoRed);
    }

    // What was chosen, from a fire beside one.
    void FeedChosen(Campfire f)
    {
        if (bigDirty || BodyStops) return;
        int fed = 0;
        for (int kind = 0; kind < fuel.Length; kind++)
            for (int many = System.Math.Min(fuel[kind], has[kind]); many > 0 && FeedsOf(kind) > 0.0; many--) { has[kind]--; f.Feed(FeedsOf(kind)); fed++; }
        System.Array.Clear(fuel, 0, fuel.Length);
        if (fed > 0) Fed(f, fed); // NoiseLab.Wood
    }

    // ---- What a fire has left, in words

    static string FireLeftEs(Campfire f) => f.Embers ? $"Brasas: quedan {Hours(f.Lasts)}." : $"Fogata: {Hours(f.left)} de llama y {Hours(f.Lasts - f.left)} de brasas.";

    // Under the picture, near one. "" = none.
    string FireSays()
    {
        Campfire near = null;
        foreach (Campfire f in campfires) if (MetresTo(f.x, f.y) <= fireTells && (near == null || MetresTo(f.x, f.y) < MetresTo(near.x, near.y))) near = f;
        return near == null ? "" : $"<color=#{FireInk}>{FireLeftEs(near)}</color> "; // in its own colour (Claudio, 2026-12-24)
    }

    // ---- To stand on it

    // 0 = no; of a flame or of lava, 1; of embers, half.
    double BurnsHere
    {
        get
        {
            foreach (var s in heatSources) if (s.y == WalkY && EastOf(s.x, WalkX) == 0) return !s.lava && EmbersAt(s.x, s.y) ? 0.5 : 1.0;
            return 0.0;
        }
    }

    // Of a battery: to the highest dry cell within 24 of who walks.
    void GoToTop()
    {
        int me = WalkerCell, best = me;
        if (me < 0) return;
        for (int k = 0; k < walkMode.Length; k++)
            if (walkMode[k] == StepRule.Walk && bigHeights[k] > bigHeights[best] && System.Math.Abs(k % walkAcross - me % walkAcross) <= 24 && System.Math.Abs(k / walkAcross - me / walkAcross) <= 24) best = k;
        walkToX = closeX / WalkCell + best % walkAcross;
        walkToY = closeY / WalkCell + best / walkAcross;
        walkGoing = true;
        walkLeft = 320;
    }

    // Of the window, for who plans a way.
    bool FireAt(int k)
    {
        foreach (var s in heatSources) if (WindowCell(s.x + 0.5, s.y + 0.5) == k) return true;
        return false;
    }
}
