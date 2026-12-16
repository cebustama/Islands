using UnityEngine;

// Play (2026-12-14): the button beside every slider takes its value from the lowest to the highest, step by step,
// to watch what it does as if it were time passing.
//
// - A step is the same as moving the slider by hand: everything that reads it is computed as always, so each
//   picture is the one that value gives. The next step waits for the last one to be on screen.
// - It goes on while its slider is in sight, also from the page to a big picture and back. Touching the slider,
//   the button again or anything else that moves the value stops it where it is. At the end it stays at the highest.
// - Not in the code nor in the checks: it only moves sliders.
public partial class NoiseLab
{
    const float PlaySteps = 50f;      // at most, from one end to the other
    const float PlayEvery = 0.1f;     // s between two steps, when the map takes less than that

    string playing;                   // the tip of the slider that plays (labels repeat), null = none
    float playValue, playNext, playBefore;
    int playSeen, playStepped;        // last frame its slider was drawn; and the one of its last step
    string playStepTip;               // the slider that took that step (the last step also stops the play)
    static Texture2D playIcon, stopIcon;

    // stepBy: 0 = a fiftieth of the range, or the last digit shown if that is larger.
    float Slider(string label, float value, float min, float max, string format, string tip, float stepBy = 0f)
    {
        if (stepBy <= 0f)
        {
            int dot = format.IndexOf('.');
            stepBy = Mathf.Max((max - min) / PlaySteps, dot < 0 ? 1f : Mathf.Pow(10f, -format.Split(';')[0].Substring(dot + 1).Length));
        }
        GUILayout.BeginHorizontal(GUILayout.Height(30f));
        GUILayout.Label(new GUIContent(label, tip), GUILayout.Width(110f));
        bool mine = playing != null && playing == tip;
        if (mine && (!GUI.enabled || Mathf.Abs(value - playValue) > stepBy)) { playing = null; mine = false; } // something else moved it
        if (playIcon == null) MakePlayIcons();
        if (GUILayout.Button(new GUIContent(mine ? stopIcon : playIcon, mine ? "Stop here." : $"Play: {label} from {min.ToString(format)} to {max.ToString(format)}, step by step."),
                GUILayout.Width(30f), GUILayout.Height(26f)))
        {
            playing = mine ? null : tip;
            mine = !mine;
            if (mine) { value = playValue = min; playNext = Time.unscaledTime + PlayEvery; }
        }
        // On Layout: what comes after the slider may change with the value, and has to be the same from Layout to Repaint.
        if (mine && Event.current.type == EventType.Layout && Time.unscaledTime >= playNext)
        {
            playBefore = value;
            playStepped = Time.frameCount;
            playStepTip = tip;
            value = playValue = Mathf.Min(max, playValue + stepBy);
            if (max - playValue < 0.01f * stepBy) { value = max; playing = null; }
            playNext = Time.unscaledTime + PlayEvery;
            GUI.changed = true;
        }
        // The map is still the one of the value before until the next frame, and so it stays while that one is computed.
        float shown = playStepped == Time.frameCount && playStepTip == tip ? playBefore : value;
        float moved = GUILayout.HorizontalSlider(shown, min, max, GUILayout.ExpandWidth(true));
        if (moved != shown)
        {
            value = moved;
            if (mine) playing = null;
        }
        else if (mine) playSeen = Time.frameCount;
        if (ValueField(tip, label, ref value, min, max, (moved != shown ? value : shown).ToString(format), tip, 50f)) playing = null;
        GUILayout.EndHorizontal();
        return value;
    }

    // ---------------------------------------------------------------------------------
    // The number beside a slider: tap it and write the value. Enter or a tap anywhere else takes it, Escape leaves it as it was.
    // Out of the range it is the nearest end. On the phone the value is written in its own keyboard.
    // ---------------------------------------------------------------------------------

    string typing, typed;             // the key of the number being written, null = none; and what is written
    string leftKey, left;             // one that was being written when another was tapped: it is taken when it is next drawn
    int typingSeen;                   // last frame it was drawn
    Rect typingRect;                  // where it is on the screen
    bool typingLeft;                  // there has been a click somewhere else
    bool typingNew;                   // just opened: take the keyboard and select it all
    TouchScreenKeyboard typingOn;     // the phone's
    const string TypingName = "value";

    // First of all in OnGUI, before any control takes the click.
    void WatchTyping()
    {
        Event e = Event.current;
        if (typing != null && !typingNew && e.type == EventType.MouseDown && !typingRect.Contains(GUIUtility.GUIToScreenPoint(e.mousePosition))) typingLeft = true;
    }

    // True, and GUI.changed, when a new value has been written: the same as moving the slider to it.
    bool ValueField(string key, string label, ref float value, float min, float max, string text, string tip, float width)
    {
        bool before = GUI.changed;
        if (typing != key)
        {
            if (leftKey == key)
            {
                leftKey = null;
                before |= Written(left, text, ref value, min, max);
            }
            bool late = before && !GUI.changed;
            if (GUILayout.Button(new GUIContent(text, tip + "\nTap the number to write it."), GUI.skin.textField, GUILayout.Width(width), GUILayout.Height(24f)))
            {
                if (typing != null) { leftKey = typing; left = typed; }
                typing = key;
                typed = text;
                typingNew = true;
                typingLeft = false;
                typingSeen = Time.frameCount;
                typingOn = TouchScreenKeyboard.isSupported ? TouchScreenKeyboard.Open(text, TouchScreenKeyboardType.NumbersAndPunctuation, false, false, false, false, label) : null;
            }
            GUI.changed = before; // opening it changes nothing
            return late;
        }
        typingSeen = Time.frameCount;
        Event e = Event.current;
        bool take = false, leave = false;
        if (typingOn != null)
        {
            GUILayout.Label(typingOn.text, GUI.skin.textField, GUILayout.Width(width), GUILayout.Height(24f));
            typed = typingOn.text;
            if (e.type == EventType.Layout)
            {
                take = typingOn.status == TouchScreenKeyboard.Status.Done || typingOn.status == TouchScreenKeyboard.Status.LostFocus;
                leave = typingOn.status == TouchScreenKeyboard.Status.Canceled;
            }
        }
        else
        {
            bool mine = GUI.GetNameOfFocusedControl() == TypingName;
            if (e.type == EventType.KeyDown && mine)
            {
                take = e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter || e.character == '\n';
                leave = e.keyCode == KeyCode.Escape;
                if (take || leave) e.Use(); // Escape would also close the big picture
            }
            GUI.SetNextControlName(TypingName);
            typed = GUILayout.TextField(typed, 12, GUILayout.Width(width), GUILayout.Height(24f));
            if (e.type == EventType.Repaint) typingRect = GUIUtility.GUIToScreenRect(GUILayoutUtility.GetLastRect());
            // Once the button is up: a field that closed in the middle of a click would take that click from the control under it.
            if (typingLeft && e.type == EventType.Layout && GUIUtility.hotControl == 0) take = true;
            if (typingNew && e.type == EventType.Repaint)
            {
                if (!mine) GUI.FocusControl(TypingName);
                else if (GUIUtility.GetStateObject(typeof(TextEditor), GUIUtility.keyboardControl) is TextEditor editor)
                {
                    editor.SelectAll();
                    typingNew = false;
                }
            }
        }
        GUI.changed = before; // a half-written number does not count
        if (!take && !leave) return false;
        typing = null;
        typingOn = null;
        GUIUtility.keyboardControl = 0;
        if (!take || !Written(typed, text, ref value, min, max)) return false;
        GUI.changed = true;
        return true;
    }

    // Takes a number as it was written, with a point or a comma. False = it is not one, or it is what was shown (the value keeps its other digits).
    static bool Written(string typed, string text, ref float value, float min, float max)
    {
        if (typed == text || !TryF(typed.Trim().Replace(',', '.'), out float written) || float.IsNaN(written)) return false;
        written = Mathf.Clamp(written, min, max);
        if (written == value) return false;
        value = written;
        return true;
    }

    // Update: its slider is not on screen any more (another page).
    void StopPlayOutOfSight()
    {
        if (typing != null && Time.frameCount - typingSeen > 5) { typing = leftKey = null; typingOn = null; }
        if (playing != null && Time.frameCount - playSeen > 5) playing = null;
    }

    // Drawn here, so as not to depend on the font of the phone having ▶ and ■.
    static void MakePlayIcons()
    {
        const int n = 32;
        Texture2D Make(System.Func<float, float, float> inside)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int i = 0; i < px.Length; i++)
                px[i] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(inside(i % n + 0.5f, i / n + 0.5f) + 0.5f)));
            t.SetPixels32(px);
            t.Apply();
            return t;
        }
        playIcon = Make((x, y) => Mathf.Min(x - 7f, 0.5f * (28f - x) - 0.866f * Mathf.Abs(y - 16f) + 0.5f));
        stopIcon = Make((x, y) => 9f - Mathf.Max(Mathf.Abs(x - 16f), Mathf.Abs(y - 16f)));
    }
}
