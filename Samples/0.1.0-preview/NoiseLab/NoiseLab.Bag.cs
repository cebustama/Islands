using UnityEngine;

// PL-14: what one carries, and what one can know of the place. Asked for by Claudio on 2026-12-24, after playing 0.14.30: a button to see the things
// one has, one to throw that lets one choose, a small mark for the wind, and the temperature and the rest with a switch.
//
// - The bag stops the time, as the map does. From it one throws, lights the torch, makes a fire or feeds it.
// - Data: four short lines in a corner of the picture; what is written there is what the rules read.
// - The wind: a small arrow in the corner, longer the stronger. It says where one's smell goes, so it is always there; it is thin and lets the ground show.
public partial class NoiseLab
{
    bool bagOpen, dataOn;

    static readonly string[] ItemSays =
    {
        "Aturde. Llega a 20 m. Donde hay grava no se acaban.",
        "Antorcha o fogata. Llega a 14 m. Bajo árboles y en orillas.",
        "Espanta sin herir. Seca, aviva el fuego 10 min.",
        "Aturde casi como una piedra y suena más. Llega a 16 m.",
    };

    void OpenBag(bool open)
    {
        bagOpen = open;
        if (!open) return;
        gameLooks = lookSet = throwing = false;
        SetIdle(false, "the bag");
        DropGoal("the bag");
        bigDirty = true;
    }

    // Over the picture. All that is pressed inside its square stays here.
    void DrawBag(Rect r, bool alive)
    {
        const float pad = 10f, row = 46f, gap = 6f, high = 36f;
        float tall = 2f * pad + 24f + has.Length * (row + gap) + high;
        var box = new Rect(r.x + 8f, r.center.y - 0.5f * tall, r.width - 16f, tall);
        DrawRect(r, new Color(GameInk.r, GameInk.g, GameInk.b, 0.45f));
        DrawRect(box, new Color(GameInk.r, GameInk.g, GameInk.b, 0.94f));
        Outline(box, GameLine);
        float y = box.y + pad, wide = box.width - 2f * pad;
        Tell(new Rect(box.x + pad, y, wide, 20f), HandsEmpty ? "No llevas nada" : "Lo que llevas", gameText, Color.white);
        y += 24f;
        for (byte kind = 0; kind < has.Length; kind++, y += row + gap)
        {
            float a = has[kind] > 0 ? 1f : 0.4f;
            if (Event.current.type == EventType.Repaint) GUI.DrawTexture(new Rect(box.x + pad, y + 4f, 36f, 36f), Sprite(0UL, false, ItemMarks[kind], ItemColours[kind]), ScaleMode.StretchToFill, true, 0f, new Color(1f, 1f, 1f, a), 0f, 0f);
            Tell(new Rect(box.x + pad + 42f, y, wide - 42f - 84f, 16f), $"{Items[kind].es}: {has[kind]} de {Items[kind].most}", gameSays2, new Color(1f, 1f, 1f, a));
            Tell(new Rect(box.x + pad + 42f, y + 15f, wide - 42f - 84f, row - 15f), ItemSays[kind], gameSays2, new Color(1f, 1f, 1f, 0.6f * a));
            if (GameButton(new Rect(box.xMax - pad - 78f, y + 6f, 78f, 32f), "Arrojar", false, alive && has[kind] > 0, false, true)) { held = kind; bagOpen = false; Arm(true); }
        }
        float third = (wide - 2f * gap) / 3f;
        Rect Does(int i) => new Rect(box.x + pad + i * (third + gap), y, third, high);
        if (GameButton(Does(0), torchOn ? "Apagar antorcha" : torchLeft > 0.0 ? "Encender antorcha" : "Antorcha (1 palo)", torchOn, alive && (torchLeft > 0.0 || has[Stick] > 0), false, true)) { SetTorch(!torchOn); bagOpen = false; }
        int takes = FireCosts;
        if (GameButton(Does(1), $"Fogata ({takes} palos)", false, alive && has[Stick] >= takes, false, true)) { bagOpen = false; LightFire(); }
        if (GameButton(Does(2), "Avivar el fuego", false, alive && FireNear() != null && has[Stick] + has[Muck] > 0, false, true)) { bagOpen = false; FeedFire(); }
        Event e = Event.current;
        if (e.type == EventType.MouseUp && r.Contains(e.mousePosition)) { if (!box.Contains(e.mousePosition)) OpenBag(false); e.Use(); }
    }

    // ---- The place in numbers

    void DrawData(Rect r)
    {
        int k = WalkWindowReady ? WalkerCell : -1;
        if (!dataOn || Event.current.type != EventType.Repaint || k < 0 || heatAdds == null || bigTemp == null) return;
        double wind = System.Math.Sqrt(windX * windX + windY * windY), under = UnderAt(k);
        string says = $"{HourText(walkHour)} · {(SunHere.z < 0.0 ? $"noche, luna al {100.0 * MoonLight:0} %" : "de día")}\n" +
            $"Aire {Celsius(bigTemp[k]) + walkAir:0} °C · sientes {BodyRule.Feels(body, FeltAt(k), under, BodyRule.Still):0} °C\n" +
            $"Viento {Num(wind, "0.0")} m/s hacia el {Towards(windX, windY)}\n" +
            $"Cuerpo {Num(body.celsius, "0.0")} °C · {(body.wet < 0.02 ? "seco" : $"mojado al {100.0 * body.wet:0} %")}" +
            (FireNear(8) is Campfire f ? $"\nFuego: {System.Math.Ceiling(f.left / 60.0):0} min" : "");
        var words = new GUIContent(says);
        Vector2 size = gameSays2.CalcSize(words);
        var at = new Rect(r.x + 4f, r.y + 4f, Mathf.Min(size.x + 10f, r.width - 60f), size.y + 6f);
        DrawRect(at, new Color(GameInk.r, GameInk.g, GameInk.b, 0.62f));
        Tell(new Rect(at.x + 5f, at.y + 3f, at.width - 6f, at.height), says, gameSays2, new Color(1f, 1f, 1f, 0.85f));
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
