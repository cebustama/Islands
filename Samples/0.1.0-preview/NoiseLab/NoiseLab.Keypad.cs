using UnityEngine;

// The keys to write a number on the phone (2026-12-16, asked by Claudio). Android's keyboard covered the lower half of
// the screen, with the panel and the number that was being written; these ones are drawn over the foot of the panel,
// so the map stays whole, and above them go the name of the slider, what is written and its range.
//
// - The first key replaces the number; OK or a tap anywhere else takes it; Cancel or the phone's back leaves it as it was.
// - A tap on them reaches nothing under them: it is read first of all in OnGUI (WatchTyping) and they are drawn last.
public partial class NoiseLab
{
    const int PadColumns = 5, PadRows = 3;
    const float PadHead = 34f, PadKey = 42f, PadGap = 4f, PadWidest = 420f;
    static readonly string[] PadKeys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", ".", "−", "Del", "Cancel", "OK" };
    static bool padAlways = false;    // the checks turn it on, to see the keys on the PC

    bool padOn;                       // the number is being written with these keys
    bool padFresh;                    // nothing pressed yet: the first key replaces what was there
    bool padHeld;                     // the finger went down on them: they also take its drag and its release
    bool padTake, padLeave;           // OK; Cancel
    int padPressed = -1;              // the key under the finger
    string padLabel;
    float padMin, padMax;
    Rect padPanel;                    // the panel they stand on
    GUIStyle padText;

    static bool PadHere => TouchScreenKeyboard.isSupported || padAlways;

    void OpenPad(string label, float min, float max)
    {
        padOn = padFresh = true;
        padTake = padLeave = false;
        padLabel = label;
        padMin = min;
        padMax = max;
    }

    Rect PadRect()
    {
        float w = Mathf.Min(PadWidest, padPanel.width), h = PadHead + PadRows * (PadKey + PadGap) + PadGap;
        return new Rect(padPanel.x + 0.5f * (padPanel.width - w), padPanel.yMax - h, w, h);
    }

    static Rect PadKeyRect(Rect pad, int k)
    {
        float w = (pad.width - PadGap * (PadColumns + 1)) / PadColumns;
        return new Rect(pad.x + PadGap + k % PadColumns * (w + PadGap), pad.y + PadHead + k / PadColumns * (PadKey + PadGap), w, PadKey);
    }

    // The minus, only where the range goes under 0.
    bool PadKeyOn(int k) => PadKeys[k] != "−" || padMin < 0f;

    // True when the event was theirs.
    bool WatchPad(Event e)
    {
        if (e.type == EventType.MouseUp && padHeld || e.type == EventType.MouseDrag && padHeld)
        {
            if (e.type == EventType.MouseUp) { padHeld = false; padPressed = -1; }
            e.Use();
            return true;
        }
        if (typing == null || !padOn) return false;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape) // the phone's back: it would also close the big picture
        {
            padLeave = true;
            e.Use();
            return true;
        }
        Rect pad = PadRect();
        if (e.type != EventType.MouseDown || !pad.Contains(e.mousePosition)) return false;
        padHeld = true;
        for (int k = 0; k < PadKeys.Length; k++)
            if (PadKeyOn(k) && PadKeyRect(pad, k).Contains(e.mousePosition)) { padPressed = k; PressPad(PadKeys[k]); }
        e.Use();
        return true;
    }

    void PressPad(string key)
    {
        if (key == "OK") { padTake = true; return; }
        if (key == "Cancel") { padLeave = true; return; }
        if (key == "Del") typed = padFresh || typed.Length == 0 ? "" : typed.Substring(0, typed.Length - 1);
        else
        {
            if (padFresh) typed = "";
            if (key == "−") typed = typed.StartsWith("-") ? typed.Substring(1) : "-" + typed;
            else if (typed.Length < 8 && (key != "." || !typed.Contains("."))) typed += key;
        }
        padFresh = false;
    }

    // After the panel, so that it goes over it.
    void DrawPad()
    {
        if (typing == null || !padOn || Event.current.type != EventType.Repaint) return;
        Rect pad = PadRect();
        DrawRect(pad, new Color(0.1f, 0.12f, 0.15f, 1f));
        DrawRect(new Rect(pad.x, pad.y, pad.width, 1f), new Color(1f, 1f, 1f, 0.35f));
        padText ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, wordWrap = false, clipping = TextClipping.Clip };
        float third = (pad.width - 16f) / 3f;
        padText.alignment = TextAnchor.MiddleLeft;
        GUI.Label(new Rect(pad.x + 8f, pad.y + 3f, third, PadHead - 8f), padLabel, padText);
        padText.alignment = TextAnchor.MiddleRight;
        GUI.Label(new Rect(pad.x + 8f + 2f * third, pad.y + 3f, third, PadHead - 8f), $"{padMin.ToString("0.##", Inv)} {(screenNow == Screens.Home ? "a" : "to")} {padMax.ToString("0.##", Inv)}", padText);
        var box = new Rect(pad.x + 8f + third + 4f, pad.y + 3f, third - 8f, PadHead - 8f);
        GUI.skin.textField.Draw(box, GUIContent.none, false, false, false, false);
        padText.alignment = TextAnchor.MiddleCenter;
        if (padFresh)
        {
            float w = padText.CalcSize(new GUIContent(typed)).x + 4f;
            DrawRect(new Rect(box.center.x - 0.5f * w, box.y + 4f, w, box.height - 8f), new Color(0.2f, 0.45f, 0.85f, 0.9f));
        }
        GUI.Label(box, padFresh ? typed : typed + "|", padText);
        Color colour = GUI.color;
        for (int k = 0; k < PadKeys.Length; k++)
        {
            GUI.color = PadKeyOn(k) ? PadKeys[k] == "OK" ? new Color(0.6f, 0.85f, 1f) : Color.white : new Color(1f, 1f, 1f, 0.3f);
            GUI.skin.button.Draw(PadKeyRect(pad, k), new GUIContent(screenNow != Screens.Home ? PadKeys[k] : PadKeys[k] == "Del" ? "Borrar" : PadKeys[k] == "Cancel" ? "Cerrar" : PadKeys[k]), false, padPressed == k, false, false);
        }
        GUI.color = colour;
    }
}
