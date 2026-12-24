using System.Collections.Generic;
using UnityEngine;

// PL-14: what one can do with what is at hand, and a fire that burns who stands on it. Asked for by Claudio on 2026-12-24, after playing 0.14.33.
// His words and the design: Documentation~/research/2026-12-24-feedback-0.14.33.md.
//
// - Mirar, pressed again, is Interactuar: one panel with all that is within reach, each thing with what can be done with it. The panels stop the time.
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

    readonly struct Deed
    {
        public readonly string[] mark;
        public readonly Color32 colour;
        public readonly string name, says, does;
        public readonly System.Action go;
        public Deed(string[] mark, Color32 colour, string name, string says, string does, System.Action go) { this.mark = mark; this.colour = colour; this.name = name; this.says = says; this.does = does; this.go = go; }
    }

    // All within reach but the fire, that has its own part of the panel.
    List<Deed> ActsHere()
    {
        var acts = new List<Deed>();
        if (!WalkWindowReady || WalkerCell < 0 || AdventureOver) return acts;
        if (StrikeHere() != null) acts.Add(new Deed(ItemMarks[StrikesWith], ItemColours[StrikesWith], "Un guanaco", $"A tu lado. Golpeas con: {Items[StrikesWith].es.ToLowerInvariant()}.", "Golpear", Strike));
        if (Reachable(out _, out _, out byte kind, out bool endless)) acts.Add(new Deed(ItemMarks[kind], ItemColours[kind], Capital(Items[kind].some), $"Llevas {has[kind]}.{(endless && kind == Stone ? " Aquí no se acaban." : "")}", "Recoger", Take));
        if (FireNear() == null && FireSpot(out _, out _, out bool hearth) && hearth) acts.Add(new Deed(FireMark, TorchColour, "Un fogón viejo", $"Bastan {HearthTakes} palos (tienes {has[Stick]}), y arde hora y media.", has[Stick] >= HearthTakes ? "Encender" : null, LightFire));
        for (int c = 0; c < 9; c++)
        {
            int at = (c + 4) % 9;
            long x = WalkX + at % 3 - 1, y = WalkY + at / 3 - 1;
            if (HearthAt(x, y) || !(PlaceEs(x, y) is string story) || story == "") continue;
            acts.Add(new Deed(BoneMark, BoneColour, "Lo que ves aquí", Capital(story) + ".", null, null));
            break;
        }
        return acts;
    }

    bool ActsAtHand => FireNear() != null || ActsHere().Count > 0;

    // Mirar, for the second time; and the chip of a fire that goes out.
    void OpenAct()
    {
        if (!ActsAtHand)
        {
            gameLooks = lookSet = false;
            looked = null;
            walkNote = noticeSaid = "nothing at hand";
            noticeAt = Time.unscaledTime;
            bigDirty = true;
            return;
        }
        System.Array.Clear(fuel, 0, fuel.Length);
        if (FireNear() is Campfire f) { if (FuelFits(f, Stick) > 0) fuel[Stick] = 1; else if (FuelFits(f, Muck) > 0) fuel[Muck] = 1; }
        OpenPanel(PanelAct); // NoiseLab.Equip
    }

    void DrawAct(Rect r, bool alive)
    {
        const float row = 40f, tallRow = 60f, gap = 6f, high = 34f;
        Campfire f = FireNear();
        List<Deed> acts = ActsHere();
        int fuels = 0;
        if (f != null) for (int kind = 0; kind < fuel.Length; kind++) if (FeedsOf(kind) > 0.0 && has[kind] > 0) fuels++;
        bool feeds = fuels > 0;
        float fire = f == null ? 0f : 20f + fuels * (row + gap) + (feeds ? 34f : 20f) + high + 2f * gap;
        PanelBox(r, fire + acts.Count * (tallRow + gap), "A tu alcance", out Rect box, out float x, out float y, out float wide);
        if (f != null)
        {
            Picture(FireMark, TorchColour, new Rect(x, y - 2f, 20f, 20f));
            Tell(new Rect(x + 26f, y, wide - 26f, 18f), FireLeftEs(f), gameSays2, GameGold);
            y += 20f;
            for (byte kind = 0; kind < fuel.Length; kind++)
            {
                if (FeedsOf(kind) <= 0.0 || has[kind] == 0) continue;
                Icon(new Rect(x, y + 5f, 30f, 30f), kind, 1f);
                Tell(new Rect(x + 38f, y + 4f, wide - 38f - 120f, 16f), Items[kind].es, gameSays2, Color.white);
                Tell(new Rect(x + 38f, y + 19f, wide - 38f - 120f, 16f), $"Tienes {has[kind]}", gameSays2, new Color(1f, 1f, 1f, 0.6f));
                float right = box.xMax - 10f;
                if (GameButton(new Rect(right - 116f, y + 3f, 36f, high), "−", false, alive && fuel[kind] > 0)) fuel[kind]--;
                Tell(new Rect(right - 80f, y + 3f, 44f, high), fuel[kind].ToString(Inv), gameText, fuel[kind] > 0 ? Color.white : new Color(1f, 1f, 1f, 0.5f));
                if (GameButton(new Rect(right - 36f, y + 3f, 36f, high), "+", false, alive && FuelFits(f, kind) > 0)) fuel[kind]++;
                y += row + gap;
            }
            double chosen = FuelChosen, lasts = Loaded(f, chosen);
            bool night = SunHere.z < 0.0, dawn = night && lasts >= 3600.0 * HoursToSunrise(), full = chosen <= 0.0 && f.Wood > FireHolds - DungFeeds;
            Tell(new Rect(x, y, wide, feeds ? 32f : 18f), !feeds ? "No llevas nada para echarle." : full ? "No cabe más leña." : chosen <= 0.0 ? "Elige cuánto echar." : $"Con eso aguanta {Hours(lasts)}, contando las brasas{(night ? dawn ? ": llega al amanecer" : ": no llega al amanecer" : "")}.", gameSays2, new Color(1f, 1f, 1f, 0.8f));
            y += feeds ? 34f : 20f;
            float half = (wide - gap) / 2f;
            if (GameButton(new Rect(x, y, half, high), "Avivar", chosen > 0.0, alive && chosen > 0.0, false, true)) { ClosePanel(); FeedChosen(); return; }
            if (GameButton(new Rect(x + half + gap, y, half, high), "Descansar", false, alive, false, true)) { OpenPanel(PanelRest); return; } // NoiseLab.Rest
            y += high + 2f * gap;
        }
        foreach (Deed a in acts)
        {
            float words = wide - 42f - (a.does == null ? 0f : 84f);
            Picture(a.mark, a.colour, new Rect(x, y + 6f, 32f, 32f));
            Tell(new Rect(x + 42f, y, words, 16f), a.name, gameSays2, Color.white);
            Tell(new Rect(x + 42f, y + 15f, words, tallRow - 15f), a.says, gameSays2, new Color(1f, 1f, 1f, 0.7f));
            if (a.does != null && GameButton(new Rect(box.xMax - 10f - 78f, y + 5f, 78f, high), a.does, false, alive, false, true)) { ClosePanel(); a.go(); return; }
            y += tallRow + gap;
        }
        PanelEnds(r, box);

        void Picture(string[] mark, Color32 colour, Rect at)
        {
            if (Event.current.type == EventType.Repaint) GUI.DrawTexture(at, Sprite(0UL, false, mark, colour), ScaleMode.StretchToFill, true, 0f, Color.white, 0f, 0f);
        }
    }

    // What was chosen, from a fire beside one.
    void FeedChosen()
    {
        Campfire f = FireNear();
        if (f == null || bigDirty || BodyStops) return;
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
        return near == null ? "" : FireLeftEs(near) + " ";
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
