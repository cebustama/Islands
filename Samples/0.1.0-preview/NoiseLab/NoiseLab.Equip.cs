using UnityEngine;

// PL-14: what is in each hand, and what one knows how to make. Asked for by Claudio on 2026-12-24, after playing 0.14.31. Design:
// Documentation~/research/2026-12-24-story-hands-and-rest.md.
//
// - A hand holds one of the things of the bag, which goes on counting there; if it is thrown or burnt, the hand is empty. A lit torch takes the left.
// - What it is for today: the right hand is what one throws first; with a stick, a bone or a stone one strikes an animal beside one; a stick is a third
//   foot in the water, uphill and on hard ground. To defend oneself has no use yet: nothing attacks until there is a puma.
// - Craft: a table of what one knows, with what each asks for. The panels stop the time, as the bag and the map.
public partial class NoiseLab
{
    const byte PanelNone = 0, PanelBag = 1, PanelHands = 2, PanelCraft = 3, PanelRest = 4;
    const byte TorchHand = 200;                  // in place of a thing
    const double StaffSaves = 0.85;              // of the effort of wading (ours: no study found, only that river guides ask for one)
    // Uphill and on hard ground (Claudio, 2026-12-24). On the level poles take more energy and not less; uphill the studies find little saved and much less
    // felt: this is of what is felt, and larger than life (research/2026-12-24-a-night-by-the-fire.md).
    const double StaffClimbs = 0.5, StaffSlope = 0.05, StaffRough = 1.3, StaffEases = 0.8; // of the effort, uphill (0.8 till 0.14.34: it was not noticed); rise over run; StepRule.Rough; of the effort, there
    const double StrikeStuns = 2.5;              // times what the same thing does thrown

    byte panel;
    bool bagOpen => panel != PanelNone;          // any of them: the time stands still
    byte rightHand = NoItem, leftHand = NoItem;
    int handChosen;                              // on the screen: 0 = the left, 1 = the right

    byte Right => RockInHands ? NoItem : rightHand != NoItem && has[rightHand] > 0 ? rightHand : NoItem;
    byte Left => RockInHands ? NoItem : torchOn ? TorchHand : leftHand != NoItem && has[leftHand] > (leftHand == Right ? 1 : 0) ? leftHand : NoItem;
    bool StaffInHand => Right == Stick || Left == Stick;

    void ClosePanel() => panel = PanelNone;

    void OpenPanel(byte which)
    {
        panel = which;
        if (which == PanelNone) return;
        gameLooks = lookSet = throwing = sensesOpen = false;
        if (which != PanelAct) acting = false; // NoiseLab.Act
        SetIdle(false, "a panel");
        DropGoal("a panel");
        bigDirty = true;
    }

    // Over the picture. All that is pressed inside its square stays here.
    void PanelBox(Rect r, float inside, string title, out Rect box, out float x, out float y, out float wide)
    {
        const float pad = 10f;
        float tall = inside + 2f * pad + 24f;
        box = new Rect(r.x + 8f, Mathf.Max(r.y, r.center.y - 0.5f * tall), r.width - 16f, tall);
        DrawRect(r, new Color(GameInk.r, GameInk.g, GameInk.b, 0.45f));
        DrawRect(box, new Color(GameInk.r, GameInk.g, GameInk.b, 0.94f));
        Outline(box, GameLine);
        x = box.x + pad;
        y = box.y + pad;
        wide = box.width - 2f * pad;
        Tell(new Rect(x, y, wide, 20f), title, gameText, Color.white);
        y += 24f;
    }

    void PanelEnds(Rect r, Rect box)
    {
        Event e = Event.current;
        if (e.type != EventType.MouseUp || !r.Contains(e.mousePosition) && !box.Contains(e.mousePosition)) return;
        if (!box.Contains(e.mousePosition)) ClosePanel();
        e.Use();
    }

    void Icon(Rect at, byte what, float a)
    {
        if (Event.current.type != EventType.Repaint || what == NoItem) return;
        Texture2D picture = what == TorchHand ? Sprite(0UL, false, TorchMark, TorchColour) : Sprite(0UL, false, ItemMarks[what], ItemColours[what]);
        GUI.DrawTexture(at, picture, ScaleMode.StretchToFill, true, 0f, new Color(1f, 1f, 1f, a), 0f, 0f);
    }

    static readonly string[] TorchMark = { ".#.", "###", ".#.", ".#.", ".#." }, FireMark = { ".#.", ".##", "###", "###", "#.#" };
    static readonly Color32 TorchColour = new Color32(0xFF, 0xB0, 0x40, 255);

    // ---- The hands

    static readonly string[] HandDoes =
    {
        "Para arrojar o golpear.",
        "Golpea. De bastón: no resbalas, y subir cansa mucho menos.",
        "Para arrojar: espanta.",
        "Para arrojar, o golpear casi como un palo.",
        "",
        "Corta ramas de lo que tengas al lado. También golpea.",
    };

    void DrawHands(Rect r, bool alive)
    {
        const float slot = 66f, row = 38f, gap = 6f;
        PanelBox(r, slot + gap + 18f + (hasEdge ? BagKinds + 1 : BagKinds) * (row + 4f) + (hasEdge ? 0f : 32f), "En las manos", out Rect box, out float x, out float y, out float wide);
        float half = (wide - gap) / 2f;
        for (int h = 0; h < 2; h++)
        {
            byte holds = h == 0 ? Left : Right;
            var at = new Rect(x + h * (half + gap), y, half, slot);
            if (GameButton(at, "", handChosen == h, true)) handChosen = h;
            Tell(new Rect(at.x, at.y + 4f, at.width, 16f), h == 0 ? "Izquierda" : "Derecha", gameSmall, new Color(1f, 1f, 1f, 0.6f));
            Icon(new Rect(at.center.x - 14f, at.y + 18f, 28f, 28f), holds, 1f);
            Tell(new Rect(at.x, at.yMax - 20f, at.width, 16f), RockInHands ? Carries == Rock ? "La roca" : "Los huesos" : holds == NoItem ? "Vacía" : holds == TorchHand ? "Antorcha" : Items[holds].es, gameSmall, Color.white);
        }
        y += slot + gap;
        bool burns = handChosen == 0 && torchOn;
        Tell(new Rect(x, y, wide, 18f), burns ? "La antorcha ocupa esta mano. Se apaga en Craft." : $"Poner en la {(handChosen == 0 ? "izquierda" : "derecha")}:", gameSays2, new Color(1f, 1f, 1f, 0.7f));
        y += 18f;
        byte now = handChosen == 0 ? Left : Right, other = handChosen == 0 ? Right : Left;
        for (byte kind = 0; kind <= Edge; kind++, y += row + 4f)
        {
            if (kind == Rock || kind == Edge && !hasEdge) { y -= row + 4f; continue; }
            bool can = alive && !burns && !RockInHands && has[kind] > (other == kind ? 1 : 0), on = now == kind;
            float a = can || on ? 1f : 0.4f;
            Icon(new Rect(x, y + 4f, 30f, 30f), kind, a);
            Tell(new Rect(x + 38f, y, wide - 38f - 82f, 16f), $"{Items[kind].es}: {has[kind]}", gameSays2, new Color(1f, 1f, 1f, a));
            Tell(new Rect(x + 38f, y + 13f, wide - 38f - 82f, 28f), HandDoes[kind], gameSays2, new Color(1f, 1f, 1f, 0.6f * a));
            if (GameButton(new Rect(box.xMax - 10f - 78f, y + 3f, 78f, 32f), on ? "Guardar" : "Empuñar", on, can || on, false, true)) Hold(handChosen, on ? NoItem : kind);
        }
        if (!hasEdge) Tell(new Rect(x, y, wide, 30f), "La derecha es lo primero que arrojas. Para golpear, ponte al lado del animal.", gameSays2, new Color(1f, 1f, 1f, 0.6f));
        PanelEnds(r, box);
    }

    void Hold(int hand, byte kind)
    {
        if (hand == 0) leftHand = kind; else rightHand = kind;
        if (hand == 1 && kind != NoItem && kind != Edge) held = kind;
        if (TraceBegin("hand", WalkerCell)) { TraceAdd("which", hand == 0 ? "left" : "right"); TraceAdd("is", kind == NoItem ? "nothing" : Items[kind].name); TraceEnd(); }
        bigDirty = true;
    }

    // With what: the right hand first. NoItem = nothing that hurts.
    byte StrikesWith => Right != NoItem && Items[Right].stuns > 0.0 ? Right : Left != NoItem && Left != TorchHand && Items[Left].stuns > 0.0 ? Left : NoItem;

    // Beside one, seen, that is up.
    Animal StrikeHere()
    {
        if (StrikesWith == NoItem) return null;
        foreach (Animal a in animals) if (a.stunned <= 0.0 && (Shown(a) || battery != null) && System.Math.Abs(a.y - WalkY) <= 1 && System.Math.Abs(EastOf(WalkX, a.x)) <= 1) return a;
        return null;
    }

    void Strike()
    {
        Animal a = StrikeHere();
        if (a == null || bigDirty || BodyStops) return;
        byte with = StrikesWith;
        faceX = System.Math.Sign(EastOf(WalkX, a.x));
        faceY = System.Math.Sign(a.y - WalkY);
        double stuns = Items[with].stuns * StrikeStuns * KeenStuns[animalKeen];
        a.stunned = stuns + 1.0; // the blow itself takes one
        a.does = Stunned;
        a.gait = SenseRule.Still;
        huntHit = true;
        if (TraceBegin("strike", WalkerCell)) { TraceAdd("with", Items[with].name); TraceAdd("animal", a.id); TraceAdd("stuns", stuns); TraceEnd(); }
        Rest(0, "a blow");
        DropGoal("a blow");
        SpendTime(WalkerCell, 1.0, BodyRule.Still + 5.0);
        stillSince = Time.unscaledTime;
        senseNote = "";
        walkNote = noticeSaid = StrikeNote + stuns.ToString("0.#", Inv) + " s";
        noticeAt = Time.unscaledTime;
        AdventureCheck(WalkerCell);
        viewStale = bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; }
    }

    const string StrikeNote = "you strike it: it stays down for ";

    // ---- What one can make

    void DrawCraft(Rect r, bool alive)
    {
        const float row = 58f, gap = 6f;
        PanelBox(r, 4f * (row + gap) + 2f, "Craft: lo que sabes hacer", out Rect box, out float x, out float y, out float wide);
        int takes = FireCosts;
        Campfire near = FireNear();
        bool dry = FireSpot(out _, out _, out _);
        if (Recipe(TorchMark, "Antorcha", torchOn || torchLeft > 0.0 ? $"Le quedan {System.Math.Ceiling(torchLeft / 60.0):0} min" : $"1 palo (tienes {has[Stick]})", "Alumbra 12 m. No calienta, y de noche te ven.", torchOn ? "Apagar" : torchLeft > 0.0 ? "Encender" : "Hacer", torchOn || torchLeft > 0.0 || has[Stick] > 0)) { ClosePanel(); SetTorch(!torchOn); }
        if (Recipe(FireMark, "Fogata", $"{takes} palos (tienes {has[Stick]}){(dry ? "" : " y suelo seco")}", takes < FireTakes ? "En este fogón bastan dos, y arde hora y media." : "Una hora de llama y media de brasas.", "Hacer", dry && has[Stick] >= takes)) { ClosePanel(); LightFire(); }
        if (Recipe(FireMark, "Avivar el fuego", near == null ? "Un fuego al lado, y bosta o un palo" : $"1 bosta (tienes {has[Muck]}) o 1 palo ({has[Stick]})", near == null ? "Cuanta más leña tiene, más despacio arde." : $"Ahora aguanta {Hours(near.Lasts)}. Con uno más, {Hours(Loaded(near, 1))}.", "Avivar", near != null && has[Stick] + has[Muck] > 0)) { ClosePanel(); FeedFire(); }
        if (Recipe(FireMark, "Cargar para la noche", near == null ? "Un fuego al lado, y la leña que quepa" : $"La leña que quepa (tienes {has[Stick]} palos y {has[Muck]} bostas)", near == null ? "Encendido y con cuatro palos más, unas 8 horas." : $"Aguantaría {Hours(Loaded(near, has[Stick] + DungFeeds * has[Muck]))}, contando las brasas.", "Cargar", near != null && has[Stick] + has[Muck] > 0)) { ClosePanel(); FeedFire(true); }
        PanelEnds(r, box);

        bool Recipe(string[] mark, string name, string needs, string says, string does, bool can)
        {
            float a = can ? 1f : 0.45f, words = wide - 42f - 84f;
            if (Event.current.type == EventType.Repaint) GUI.DrawTexture(new Rect(x, y + 10f, 36f, 36f), Sprite(0UL, false, mark, TorchColour), ScaleMode.StretchToFill, true, 0f, new Color(1f, 1f, 1f, a), 0f, 0f);
            Tell(new Rect(x + 42f, y, words, 16f), name, gameSays2, new Color(1f, 1f, 1f, a));
            Tell(new Rect(x + 42f, y + 14f, words, 16f), needs, gameSays2, new Color(GameGold.r, GameGold.g, GameGold.b, a));
            Tell(new Rect(x + 42f, y + 28f, words, 30f), says, gameSays2, new Color(1f, 1f, 1f, 0.6f * a));
            bool pressed = GameButton(new Rect(box.xMax - 10f - 78f, y + 12f, 78f, 34f), does, false, alive && can, false, true);
            y += row + gap;
            return pressed;
        }
    }

    // ---- The senses: what is drawn of them. The rules always run (Claudio, 2026-12-24: it was not clear)

    bool sensesOpen;
    Rect sensesAt;

    void DrawSensesPanel(Rect r, bool can)
    {
        const float row = 32f, pad = 8f;
        float tall = 3f * (row + 4f) + 34f + 2f * pad;
        sensesAt = new Rect(r.x + 4f, r.yMax - tall - 4f, r.width - 8f, tall);
        DrawRect(sensesAt, new Color(GameInk.r, GameInk.g, GameInk.b, 0.9f));
        Outline(sensesAt, GameLine);
        float x = sensesAt.x + pad, y = sensesAt.y + pad, wide = sensesAt.width - 2f * pad;
        if (Row("Vista", sensesOn, "Oscurece lo que no ves desde aquí.")) { sensesOn = !sensesOn; WriteHands(); }
        if (Row("Mi ruido", showNoise, "Línea azul: hasta dónde te oye un guanaco.")) { showNoise = !showNoise; WriteHands(); }
        if (Row("Mi olor", showSmell, "Línea naranja: hasta dónde el viento lleva tu olor.")) { showSmell = !showSmell; WriteHands(); }
        Tell(new Rect(x, y, wide, 32f), "Esto solo cambia lo que se dibuja: ves, oyes y hueles siempre. Lo que tú hueles llega en hilos con el viento.", gameSays2, new Color(1f, 1f, 1f, 0.6f));

        bool Row(string name, bool on, string says)
        {
            bool pressed = GameButton(new Rect(x, y, 80f, row), name, on, can, false, true);
            Tell(new Rect(x + 88f, y + 1f, wide - 88f, row), says, gameSays2, new Color(1f, 1f, 1f, on ? 0.9f : 0.6f));
            y += row + 4f;
            return pressed;
        }
    }
}
