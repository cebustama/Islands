using UnityEngine;

// PL-14: what one carries, and what one can know of the place. Asked for by Claudio on 2026-12-24, after playing 0.14.30: a button to see the things
// one has, one to throw that lets one choose, a small mark for the wind, and the temperature and the rest with a switch.
//
// - The bag stops the time, as the map does. From it one throws; what one makes is in Craft, and what one holds in Equipo (NoiseLab.Equip).
// - Data: four short lines in a corner of the picture; what is written there is what the rules read.
// - The wind: a small arrow in the corner, longer the stronger. It says where one's smell goes, so it is always there; it is thin and lets the ground show.
public partial class NoiseLab
{
    bool dataOn, toolsOpen = true;

    static readonly string[] ItemSays =
    {
        "Aturde. Llega a 20 m.",
        "Bastón, antorcha o leña. Flota.",
        "Espanta. Aviva el fuego.",
        "Aturde y suena mucho. 16 m.",
    };

    // Its weight (Claudio, 2026-12-24: without a limit it does not feel right). The kilos of each thing are in Items; these are ours: a night by the fire
    // takes some 4 kg of wood, and then there is little room for stones. One day, a better bag and a stronger body.
    const double CarryMost = 8.0, CarryLight = 4.0, CarryTires = 0.5; // kg; up to where it is not noticed; how much more effort with all of it
    double Carried { get { double all = 0.0; for (int i = 0; i < BagKinds; i++) all += has[i] * Items[i].kilos; return all; } }
    double Room => System.Math.Max(0.0, CarryMost - Carried);
    bool FitsBag(int kind) => !RockInHands && (Heavy((byte)kind) ? !torchOn : Items[kind].kilos <= Room + 1e-6); // with the rock in one's hands, nothing: NoiseLab.Roll
    double Laden(double effort) => effort * (1.0 + CarryTires * System.Math.Min(1.0, System.Math.Max(0.0, Carried - CarryLight) / (CarryMost - CarryLight))) * (RockInHands ? 1.0 + CarryTires : 1.0);
    string WeighsEs(int kind) => RockInHands ? "tienes las manos ocupadas" : Heavy((byte)kind) ? $"{Items[kind].kilos:0} kg: " + (torchOn ? "hacen falta las dos manos, y llevas la antorcha" : "ocupa las dos manos, sin palo y sin correr") : $"{Num(Items[kind].kilos, "0.0")} kg; te caben {Num(Room, "0.0")}"; // short: it has to fit in a chip

    // One of them to the ground, where one stands or beside. Dung breaks.
    void Leave(byte kind)
    {
        if (has[kind] == 0 || bigDirty || BodyStops) return;
        has[kind]--;
        if (Heavy(kind)) held = Stone;
        if (kind == Ribs) PutBones(); else Falls(kind, WalkX, WalkY); // NoiseLab.Items
        if (TraceBegin("leave", WalkerCell)) { TraceAdd("is", Items[kind].name); TraceAdd("has", has[kind]); TraceAdd("kilos", Carried); TraceEnd(); }
        bigDirty = true;
    }

    void OpenBag(bool open) => OpenPanel(open ? PanelBag : PanelNone); // NoiseLab.Equip

    void DrawBag(Rect r, bool alive)
    {
        const float row = 46f, gap = 6f, fold = 28f;
        PanelBox(r, BagKinds * (row + gap) - gap + (hasEdge ? gap + fold + (toolsOpen ? gap + row : 0f) : 0f), Carried <= 0.0 ? "No llevas nada" : $"Llevas {Num(Carried, "0.0")} de {CarryMost:0} kg{(Carried > CarryLight ? ": te cansas más" : "")}", out Rect box, out float x, out float y, out float wide);
        for (byte kind = 0; kind < BagKinds; kind++, y += row + gap)
        {
            float a = has[kind] > 0 ? 1f : 0.4f;
            Icon(new Rect(x, y + 4f, 36f, 36f), kind, a);
            Tell(new Rect(x + 42f, y, wide - 42f - 132f, 16f), $"{Items[kind].es}: {has[kind]}{(has[kind] > 0 ? $" · {Num(has[kind] * Items[kind].kilos, "0.0")} kg" : "")}", gameSays2, new Color(1f, 1f, 1f, a));
            Tell(new Rect(x + 42f, y + 15f, wide - 42f - 132f, row - 15f), ItemSays[kind], gameSays2, new Color(1f, 1f, 1f, 0.6f * a));
            if (GameButton(new Rect(box.xMax - 10f - 126f, y + 6f, 60f, 32f), "Soltar", false, alive && !bigDirty && has[kind] > 0, false, true)) Leave(kind);
            if (GameButton(new Rect(box.xMax - 10f - 60f, y + 6f, 60f, 32f), "Arrojar", false, alive && has[kind] > 0 && !RockInHands, false, true)) { ClosePanel(); Arm(true); held = kind; }
        }
        if (hasEdge) // the tools (Claudio, 2026-12-26: it was in no list, and there was no telling how to use it)
        {
            if (Fold(new Rect(x, y, wide, fold), "Herramientas", toolsOpen)) toolsOpen = !toolsOpen;
            y += fold + gap;
        }
        if (hasEdge && toolsOpen)
        {
            bool cuts = BranchesNear(out long bx, out long by), fits = FitsBag(Stick), on = Right == Edge;
            Icon(new Rect(x, y + 4f, 36f, 36f), Edge, 1f);
            Tell(new Rect(x + 42f, y, wide - 42f - 132f, 16f), Items[Edge].es, gameSays2, Color.white);
            Tell(new Rect(x + 42f, y + 15f, wide - 42f - 132f, row - 15f), !cuts ? "Corta ramas: ponte junto a un arbusto o un árbol." : fits ? "Corta un palo de las ramas de al lado." : "Un palo no te cabe.", gameSays2, cuts && fits ? new Color(1f, 1f, 1f, 0.6f) : NoRed);
            var cut = new Rect(box.xMax - 10f - 126f, y + 6f, 60f, 32f);
            if (!cuts || !fits) ShutButton(cut, "Cortar");
            else if (GameButton(cut, "Cortar", false, alive && !bigDirty, false, true)) { ClosePanel(); TakeFrom(bx, by, Stick, false); }
            if (GameButton(new Rect(box.xMax - 10f - 60f, y + 6f, 60f, 32f), on ? "Guardar" : "Empuñar", on, alive && !RockInHands, false, true)) Hold(1, on ? NoItem : Edge);
        }
        PanelEnds(r, box);
    }

    // ---- The place in numbers

    void DrawData(Rect r, bool can)
    {
        // Its tab, over the picture or, without room there, in its corner (Claudio, 2026-12-26).
        const float tab = 26f;
        bool outside = r.y >= tab + 4f, enabled = GUI.enabled;
        WorldStyles();
        GUI.enabled = enabled && can && !bagOpen;
        var tabAt = new Rect(r.x, outside ? r.y - tab + 1f : r.y, 84f, tab);
        if (!outside) DrawRect(tabAt, new Color(GameInk.r, GameInk.g, GameInk.b, 0.62f));
        if (Fold(tabAt, "Datos", dataOn, true)) { dataOn = !dataOn; WriteHands(); }
        GUI.enabled = enabled;
        int k = WalkWindowReady ? WalkerCell : -1;
        if (!dataOn || Event.current.type != EventType.Repaint || k < 0 || heatAdds == null || bigTemp == null || bigHeights == null) return;
        double wind = System.Math.Sqrt(windX * windX + windY * windY), under = UnderAt(k);
        string says = $"{Capital(BiomeEs(k))} · {((double)bigHeights[k] - threshold) * MetresPerHeight:0} msnm\n" +
            $"{HourText(walkHour)} · {(SunHere.z < 0.0 ? $"noche, luna al {100.0 * MoonLight:0} %" : "de día")}\n" +
            $"Aire {Celsius(bigTemp[k]) + walkAir:0} °C · sientes {BodyRule.Feels(body, FeltAt(k), under, BodyRule.Still):0} °C\n" +
            $"Viento {Num(wind, "0.0")} m/s hacia el {Towards(windX, windY)}\n" +
            $"Cuerpo {Num(body.celsius, "0.0")} °C · {(body.wet < 0.02 ? "seco" : $"mojado al {100.0 * body.wet:0} %")}" +
            (FireNear(8) is Campfire f ? $"\n<color=#{FireInk}>Fuego: {(f.Embers ? "" : $"llama {Hours(f.left)}, ")}brasas {Hours(f.Lasts - f.left)}</color>" : "");
        var words = new GUIContent(says);
        Vector2 size = gameSays2.CalcSize(words);
        var at = new Rect(r.x + 4f, r.y + (outside ? 4f : tab + 2f), Mathf.Min(size.x + 10f, r.width - 60f), size.y + 6f);
        DrawRect(at, new Color(GameInk.r, GameInk.g, GameInk.b, 0.62f));
        Tell(new Rect(at.x + 5f, at.y + 3f, at.width - 6f, at.height), says, gameSays2, new Color(1f, 1f, 1f, 0.85f));
    }

    // By BiomeType, with the names of Chile where one fits (Claudio, 2026-12-24).
    static readonly string[] BiomeNamesEs = { "agua", "nieves", "tundra", "bosque austral", "estepa fría", "matorral", "bosque templado", "selva valdiviana", "desierto", "pastizal", "bosque tropical seco", "selva tropical" };

    // Of a cell of the window: that of its climate, with the water its ground holds, as Read says it.
    string BiomeEs(int k)
    {
        bool land = cellTypes[k] > CellJob.Shallow && cellFacts != null && cellFacts.Length == cellTypes.Length * CellJob.Facts;
        float t = land ? cellFacts[k * CellJob.Facts + CellJob.FactTemp] : bigTemp[k], m = land ? cellFacts[k * CellJob.Facts + CellJob.FactMoist] : bigMoist[k];
        int tBands = Islands.PCG.Layout.Maps.BiomeTable.TemperatureBands, mBands = Islands.PCG.Layout.Maps.BiomeTable.MoistureBands;
        int biome = (int)Islands.PCG.Layout.Maps.BiomeTable.WhittakerTable[Mathf.Clamp((int)(t * tBands), 0, tBands - 1) * mBands + Mathf.Clamp((int)(m * mBands), 0, mBands - 1)];
        return biome < BiomeNamesEs.Length ? BiomeNamesEs[biome] : "";
    }

    // Where the wind goes to: part of the picture.
    void DrawWind(Color32[] pixels, int wide)
    {
        double speed = System.Math.Sqrt(windX * windX + windY * windY);
        if (speed < 0.3) return;
        double unit = wide / 256.0, dx = windX / speed, dy = windY / speed, half = (4.0 + 1.1 * System.Math.Min(8.0, speed)) * unit, cx = wide - 16.0 * unit, cy = wide - 16.0 * unit;
        for (double s = -half; s < half; s += 0.5 * unit)
        {
            float a = (float)(0.15 + 0.4 * (s + half) / (2.0 * half)); // the tail fades
            int px = (int)(cx + s * dx), py = (int)(cy + s * dy), t = Mathf.Max(1, (int)(0.5 * unit));
            for (int v = -t; v <= t; v++) for (int u = -t; u <= t; u++) Dot(pixels, wide, px + u, py + v, new Color32(235, 250, 255, 255), 0.35f * a);
        }
        Chevron(pixels, wide, cx + half * dx, cy + half * dy, dx, dy, 3.2 * unit, new Color32(235, 250, 255, 255), SignDark, 0.65f);
    }
}
