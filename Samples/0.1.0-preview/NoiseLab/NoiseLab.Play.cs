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
        GUILayout.Label(new GUIContent((moved != shown ? value : shown).ToString(format), tip), GUILayout.Width(50f));
        GUILayout.EndHorizontal();
        return value;
    }

    // Update: its slider is not on screen any more (another page).
    void StopPlayOutOfSight()
    {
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
