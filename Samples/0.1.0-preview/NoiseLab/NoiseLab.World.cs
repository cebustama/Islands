using UnityEngine;

// PL-14: the world, made on Home. Asked for by Claudio (2026-12-25), after showing the app to someone: create a world, choose a point and
// explore it, without the tools. Measured and designed in Documentation~/research/2026-12-25-world-on-home.md.
//
// - A tab hangs from the planet. Open, its knobs take the place of the choices of the game, and Play stays: first the world, then the game.
// - Few knobs, in the order of how much each one changes the planet (measured); two more, of the climate, behind a second tab.
// - They are the same fields as the sliders of the tools: this is another hand on them, and what is made here is what the tools have.
// - The world is made again when the finger lifts: seconds, in the main thread. It says so first, and once that is drawn Update begins.
// - This device remembers the world, until a build brings another test map (as NoiseLab.TestMap does with the default).
public partial class NoiseLab
{
    const string WorldKey = "NoiseLab.world", GameLastWorldKey = "NoiseLab.gameLastWorld";

    sealed class Knob
    {
        public string name, says;
        public float low, high, step;
        public bool log, more;                       // by factors and not by differences; behind the second tab
        public System.Func<NoiseLab, float> get;
        public System.Action<NoiseLab, float> set;
        public System.Func<NoiseLab, float, string> tell;
    }

    static readonly Knob[] Knobs =
    {
        new Knob { name = "Continentes", says = "A la izquierda, uno enorme; a la derecha, un mundo de islas.", low = 0.08f, high = 0.6f, step = 0.01f, log = true,
            get = l => l.GetField(FCont).frequency, set = (l, v) => { NoiseField f = l.GetField(FCont); f.frequency = SnapFrequency(v); l.SetField(FCont, f); },
            tell = (l, v) => v < 0.115f ? "uno enorme" : v < 0.215f ? "grandes" : v < 0.4f ? "medianos" : "islas" },
        new Knob { name = "Nivel del mar", says = "Cuánto del planeta queda bajo el agua.", low = 0f, high = 100f, step = 1f,
            get = l => l.waterPercent, set = (l, v) => { l.waterMode = WaterMode.Percentage; l.waterPercent = v; },
            tell = (l, v) => $"{v:0} % agua" },
        new Knob { name = "Temperatura", says = "La media de la tierra firme. Mueve el hielo, los bosques y los desiertos, y el frío que pasarás.", low = 0.5f, high = 1f, step = 0.01f,
            get = l => l.baseTemperature, set = (l, v) => l.baseTemperature = v,
            tell = (l, v) => l.worldDry ? $"{l.worldMean + 36.0 * (v - l.baseTemperature):0} °C" : "sin tierra" },
        new Knob { name = "Tiempo", says = "Los ríos abren valles, vacían los lagos y gastan las montañas.", low = 0f, high = 1f, step = 0.01f,
            get = l => l.erosionAge, set = (l, v) => l.erosionAge = v,
            tell = (l, v) => v < 0.05f ? "recién hecho" : v < 0.4f ? "joven" : v < 0.8f ? "maduro" : "viejo" },
        new Knob { name = "Humedad", says = "De un mundo de estepas a uno de selvas.", low = 0f, high = 0.8f, step = 0.01f, more = true,
            get = l => l.moistureNoiseAmplitude, set = (l, v) => l.moistureNoiseAmplitude = v,
            tell = (l, v) => v < 0.15f ? "seco" : v < 0.45f ? "templado" : v < 0.65f ? "húmedo" : "empapado" },
        new Knob { name = "Polos", says = "Cuánto más frío hace lejos del ecuador.", low = 0.1f, high = 0.9f, step = 0.01f, more = true,
            get = l => l.latitudeEffect, set = (l, v) => l.latitudeEffect = v,
            tell = (l, v) => v < 0.3f ? "suaves" : v < 0.65f ? "fríos" : "helados" }
    };

    const int SeedMost = 999999;
    bool worldOpen, worldMore;
    int worldHeld = -1, worldTold = -1;   // the knob under the finger; the last one touched, whose line is shown
    float worldWaiting;                   // where it is
    int worldStep;                        // 0 = made; 1 = asked for; 2 = that has been drawn; 3 = being made
    System.Action worldChange;
    float[] worldFirst;                   // seed and knobs of the map the app opened with
    bool worldDry = true;                 // it has land
    double worldMean;                     // °C, of the land, by its area
    string gameLastWorld = "";            // the world of the last game
    GUIStyle worldLeft, worldRight, worldSmall, worldSmallMiddle;
    static Texture2D foldOpen, foldShut;

    float[] WorldNow()
    {
        var now = new float[Knobs.Length + 1];
        now[0] = seed;
        for (int k = 0; k < Knobs.Length; k++) now[k + 1] = Knobs[k].get(this);
        return now;
    }

    string WorldText() => string.Join(";", System.Array.ConvertAll(WorldNow(), F));

    void SetWorld(float[] to)
    {
        seed = (int)to[0];
        for (int k = 0; k < Knobs.Length; k++) if (Knobs[k].get(this) != to[k + 1]) Knobs[k].set(this, to[k + 1]);
    }

    bool WorldIsFirst()
    {
        if (worldFirst == null) return true;
        float[] now = WorldNow();
        for (int k = 0; k < now.Length; k++) if (now[k] != worldFirst[k]) return false;
        return true;
    }

    // As the app opens, after its first map.
    void WorldBegins()
    {
        worldFirst = WorldNow();
        string[] kept = PlayerPrefs.GetString(WorldKey, "").Split('|');
        if (kept.Length != 2 || kept[1] != TestStamp()) return;
        string[] by = kept[0].Split(';');
        if (by.Length != worldFirst.Length) return;
        var to = new float[by.Length];
        for (int k = 0; k < by.Length; k++) if (!TryF(by[k], out to[k])) return;
        to[0] = Mathf.Clamp(to[0], int.MinValue / 2, int.MaxValue / 2);
        for (int k = 0; k < Knobs.Length; k++) if (to[k + 1] != worldFirst[k + 1]) to[k + 1] = Mathf.Clamp(to[k + 1], Knobs[k].low, Knobs[k].high);
        SetWorld(to);
        dirty = true;
    }

    static string TestStamp() // which test map it was made over (a hash of ours: string.GetHashCode may differ from one run to another)
    {
        uint h = 17;
        foreach (char c in TestCode) h = h * 31 + c;
        return h.ToString(Inv);
    }

    void AskWorld(System.Action change)
    {
        if (worldStep != 0 || adventureAsked != 0) return;
        worldChange = change;
        worldStep = 1;
        gameSays = "";
    }

    // Update, on Home. True = there is a change on its way, and the planet waits.
    bool WorldStep()
    {
        if (worldStep == 1) return true;
        if (worldStep != 2) return false;
        worldStep = 3;
        worldWatch.Restart();
        worldChange();
        worldChange = null;
        dirty = true; // computed as the next Update begins, and then the planet
        if (WorldIsFirst()) PlayerPrefs.DeleteKey(WorldKey); else PlayerPrefs.SetString(WorldKey, WorldText() + "|" + TestStamp());
        PlayerPrefs.Save();
        return true;
    }

    readonly System.Diagnostics.Stopwatch worldWatch = new System.Diagnostics.Stopwatch();

    void WorldDone()
    {
        worldStep = 0;
        Debug.Log($"World made in {worldWatch.Elapsed.TotalMilliseconds:0} ms: {WorldText()}"); // for the phone's log
    }

    // With the planet's picture just made: bigTemp and bigHeights are still its.
    void WorldMade()
    {
        double sum = 0.0, area = 0.0;
        int wide = planetMap.width, high = planetMap.height;
        if (bigTemp != null && bigTemp.Length == wide * high)
            for (int j = 0; j < high; j++)
            {
                double cos = System.Math.Cos(((j + 0.5) / high - 0.5) * System.Math.PI);
                for (int i = 0; i < wide; i++) if (bigHeights[j * wide + i] >= threshold) { sum += cos * Celsius(bigTemp[j * wide + i]); area += cos; }
            }
        worldMean = area > 0.0 ? sum / area : 0.0;
        worldDry = area > 0.0;
    }

    // The tab under the planet, at its left.
    void WorldTab(Rect map)
    {
        if (!RiversAvailable) return;
        if (Fold(new Rect(map.x, map.yMax - 1f, 92f, 28f), "Mundo", worldOpen)) { worldOpen = !worldOpen; worldTold = -1; }
        if (worldOpen && planetMap != null) DrawHomeLayers(map); // NoiseLab.HomeMap
    }

    bool Fold(Rect r, string name, bool open, bool over = false) // over: what it opens hangs under it already
    {
        if (foldOpen == null)
        {
            foldOpen = MakeIcon((x, y) => Mathf.Min(24f - y, 0.5f * (y - 6f) - 0.866f * Mathf.Abs(x - 16f) + 0.5f));
            foldShut = MakeIcon((x, y) => Mathf.Min(x - 8f, 0.5f * (26f - x) - 0.866f * Mathf.Abs(y - 16f) + 0.5f));
        }
        bool pressed = GameButton(r, "", open);
        Color ink = open ? GameGold : new Color(1f, 1f, 1f, 0.8f), before = GUI.color;
        GUI.color = ink;
        GUI.DrawTextureWithTexCoords(new Rect(r.x + 9f, r.center.y - 6f, 12f, 12f), open ? foldOpen : foldShut, open && over ? new Rect(0f, 1f, 1f, -1f) : new Rect(0f, 0f, 1f, 1f));
        GUI.color = before;
        Tell(new Rect(r.x + 27f, r.y, r.width - 30f, r.height), name, worldLeft, ink);
        return pressed;
    }

    void WorldStyles()
    {
        if (worldLeft != null) return;
        worldLeft = new GUIStyle(gameText) { alignment = TextAnchor.MiddleLeft };
        worldSmall = new GUIStyle(gameText) { fontSize = 11, alignment = TextAnchor.MiddleLeft };
        worldSmallMiddle = new GUIStyle(gameText) { fontSize = 11 };
        worldRight = new GUIStyle(gameSmall) { alignment = TextAnchor.MiddleRight, wordWrap = false };
    }

    // The knobs, from y down.
    void DrawWorld(ref float y, float x, float wide)
    {
        const float row = 37f, names = 104f, values = 82f;
        // The seed: its number, another one, and back to the world of the app.
        Tell(new Rect(x, y, names, row), "Semilla", worldLeft, Color.white);
        GUILayout.BeginArea(new Rect(x + names, y + 5f, 84f, 28f));
        float written = seed;
        if (ValueField("world-seed", "Semilla", ref written, 0f, SeedMost, seed.ToString(Inv), "", 80f)) { int to = Mathf.RoundToInt(written); AskWorld(() => seed = to); }
        GUILayout.EndArea();
        if (GameButton(new Rect(x + names + 88f, y + 4f, 70f, 29f), "Al azar", false)) { int to = new System.Random().Next(1, SeedMost + 1); AskWorld(() => seed = to); }
        if (!WorldIsFirst() && GameButton(new Rect(x + wide - 76f, y + 4f, 76f, 29f), "Original", false)) AskWorld(() => SetWorld(worldFirst));
        y += row;
        for (int pass = 0; pass < 2; pass++)
        {
            if (pass == 1)
            {
                if (Fold(new Rect(x, y + 4f, 116f, 26f), "Más clima", worldMore)) worldMore = !worldMore;
                y += row;
                if (!worldMore) break;
            }
            for (int k = 0; k < Knobs.Length; k++)
            {
                if (Knobs[k].more != (pass == 1) || Knobs[k].log && heightSource != HeightSource.Splines) continue;
                float value = worldHeld == k ? worldWaiting : Knobs[k].get(this);
                Tell(new Rect(x, y, names, row), Knobs[k].name, worldLeft, worldHeld == k ? GameGold : Color.white);
                KnobLine(k, new Rect(x + names, y, wide - names - values, row), value);
                Tell(new Rect(x + wide - values, y, values, row), Knobs[k].tell(this, worldHeld == k ? worldWaiting : value), worldRight, worldHeld == k ? GameGold : new Color(1f, 1f, 1f, 0.75f));
                y += row;
            }
        }
        Tell(new Rect(x, y, wide, 34f), worldTold >= 0 ? Knobs[worldTold].says : worldTold <= -2 ? HomeLayerSays[-2 - worldTold] : "El mundo se rehace al soltar cada mando. Después, toca el mapa donde quieras empezar.", gameSmall, new Color(1f, 1f, 1f, 0.6f));
        y += 42f;
    }

    // A thin line with a round knob; the whole row takes the finger.
    void KnobLine(int k, Rect r, float value)
    {
        Knob knob = Knobs[k];
        Event e = Event.current;
        int id = GUIUtility.GetControlID("knob".GetHashCode() + k, FocusType.Passive);
        const float side = 9f;
        float left = r.x + side, across = r.width - 2f * side;
        switch (e.GetTypeForControl(id))
        {
            case EventType.MouseDown:
                if (!GUI.enabled || !r.Contains(e.mousePosition)) break;
                GUIUtility.hotControl = id;
                worldHeld = worldTold = k;
                worldWaiting = At(e.mousePosition.x);
                e.Use();
                break;
            case EventType.MouseDrag:
                if (GUIUtility.hotControl != id) break;
                worldWaiting = At(e.mousePosition.x);
                e.Use();
                break;
            case EventType.MouseUp:
                if (GUIUtility.hotControl != id) break;
                GUIUtility.hotControl = 0;
                worldHeld = -1;
                float to = worldWaiting;
                if (to != knob.get(this)) AskWorld(() => knob.set(this, to));
                e.Use();
                break;
            case EventType.Repaint:
                float where = Mathf.Clamp01(knob.log ? Mathf.Log(value / knob.low) / Mathf.Log(knob.high / knob.low) : (value - knob.low) / (knob.high - knob.low)), at = left + where * across;
                DrawRect(new Rect(left, r.center.y - 1f, across, 2f), new Color(1f, 1f, 1f, 0.22f));
                DrawRect(new Rect(left, r.center.y - 1f, at - left, 2f), GameGold);
                float half = worldHeld == k ? 8f : 6f;
                DrawRect(new Rect(at - half, r.center.y - half, 2f * half, 2f * half), GameGold);
                break;
        }

        float At(float px)
        {
            float t = Mathf.Clamp01((px - left) / across), v = knob.log ? knob.low * Mathf.Pow(knob.high / knob.low, t) : Mathf.Lerp(knob.low, knob.high, t);
            return Mathf.Clamp(Mathf.Round(Mathf.Round(v / knob.step) * knob.step * 100f) / 100f, knob.low, knob.high);
        }
    }

    // Over the planet, while it is made again.
    void WorldVeil(Rect map)
    {
        if (worldStep == 0) return;
        DrawRect(map, new Color(GameInk.r, GameInk.g, GameInk.b, 0.6f));
        Tell(map, "Haciendo el mundo…", gameText, Color.white);
        if (worldStep == 1 && Event.current.type == EventType.Repaint) worldStep = 2;
    }
}
