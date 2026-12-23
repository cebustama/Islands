using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// Record (2026-12-20): with the round button beside a play on, a play is kept as pictures, one per step, to make a video of it.
//
// - What is kept: the picture on screen (the big one, or the panel of the view) as it is computed, not the screen, with a strip
//   over it: the app and its version, the date, the slider and its value. One PNG per step, without loss.
// - Where: <outputs>/<date>/<version>_<slider>_<time>/ with frame_0000.png…, list.txt (the order and how long each one lasts,
//   as ffmpeg's concat reads it) and info.txt (the code at both ends, the values, the time each step took).
//   <outputs> is <project>/NoiseLab-outputs in the editor and persistentDataPath/NoiseLab-outputs on a phone.
// - The video: in the editor, ffmpeg (if it is in the PATH) joins them into <the same name>.mp4 beside the folder. A phone
//   only keeps the folder; it is joined on the PC with the same list.txt.
// - Cost: the pixels are copied in the main thread (one copy of the picture per step); the strip, the PNG and the file are
//   made in another thread, one after another. Nothing of the map reads any of this: with the button off, nothing runs.
// - Not in the code nor in the checks.
public partial class NoiseLab
{
    const float RecordFrameSeconds = 0.1f, RecordLastSeconds = 1.5f; // in the video; the real time of each step is in info.txt

    bool recordPlays;                 // the round button: the next play is recorded
    bool recordWant;                  // a step was taken: its picture is kept once it has been computed
    Recording rec;                    // the one being made, null = none
    volatile string recordStatus = "";
    string recordShown;
    string recordFolder, recordName;  // a battery's: where its recordings go and what each is called (null = by date and slider)
    string recordFirst;               // what the summary said at the first picture of the last recording
    Task recordTail;                  // the saving of the last one
    bool RecordingIdle => rec == null && (recordTail == null || recordTail.IsCompleted);
    float recordStatusAt;
    static Texture2D recIcon;

    sealed class Recording
    {
        public string dir, name, label, format, source, codeAtStart, summaryAtStart, app;
        public bool still; // one picture, no slider
        public float min, max;
        public readonly List<string> values = new List<string>();
        public readonly List<string> foots = new List<string>(); // on foot: what the lines at the foot of the window said
        public readonly List<float> stepMs = new List<float>();
        public float lastAt;
        public int frames, width, height;
        public Task tail = Task.CompletedTask;
        public volatile string error;
    }

    static string OutputsDir() => Application.isEditor
        ? System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "NoiseLab-outputs"))
        : System.IO.Path.Combine(Application.persistentDataPath, "NoiseLab-outputs");

    static string Slug(string text)
    {
        var sb = new System.Text.StringBuilder();
        foreach (char c in text.ToLowerInvariant())
            if (c >= 'a' && c <= 'z' || c >= '0' && c <= '9') sb.Append(c);
            else if (sb.Length > 0 && sb[sb.Length - 1] != '-') sb.Append('-');
        return sb.ToString().Trim('-');
    }

    // The round button, to the left of a play. It changes nothing of the map.
    void RecordButton()
    {
        if (recIcon == null) recIcon = MakeIcon((x, y) => 8f - Mathf.Sqrt((x - 16f) * (x - 16f) + (y - 16f) * (y - 16f)));
        bool before = GUI.changed;
        Color colour = GUI.contentColor;
        GUI.contentColor = recordPlays ? new Color(1f, 0.25f, 0.2f) : new Color(1f, 1f, 1f, 0.3f);
        if (GUILayout.Button(new GUIContent(recIcon, recordPlays ? "Recording is on: the next play is kept as pictures and, in the editor, as a video, in NoiseLab-outputs. Tap to turn it off."
                : "Record: the next play is kept as pictures, one per step, and in the editor as a video, in NoiseLab-outputs. It is the same button beside every slider."),
                GUILayout.Width(26f), GUILayout.Height(26f))) recordPlays = !recordPlays;
        GUI.contentColor = colour;
        GUI.changed = before;
    }

    // A play has just started (NoiseLab.Play).
    void StartRecording(string label, float min, float max, string format)
    {
        bool asked = recordFolder != null; // a battery records always
        if (!recordPlays && !asked || rec != null) return;
        var now = System.DateTime.Now;
        string name = asked ? recordName : $"{Application.version}_{Slug(label)}_{now:HHmmss}";
        rec = new Recording
        {
            name = name, label = label ?? "Picture", still = label == null, format = format, min = min, max = max,
            dir = System.IO.Path.Combine(asked ? recordFolder : System.IO.Path.Combine(OutputsDir(), now.ToString("yyyy-MM-dd")), name),
            source = bigPicture != null ? $"{BigColourNames[(int)bigColour]} {ScaleName(BigSpan)}" : "View",
            app = $"{Application.productName} {Application.version}",
            lastAt = Time.realtimeSinceStartup
        };
        recordWant = true;
        recordStatus = $"Recording {rec.label}…";
        recordStatusAt = Time.unscaledTime;
    }

    // Update, after the pictures: keeps the picture of the last step once it is the one of its value, and ends with the play.
    void RecordStep()
    {
        if (rec == null) return;
        if (recordWant && !dirty && !(bigPicture != null && bigDirty))
        {
            recordWant = false;
            KeepFrame();
        }
        if (!recordWant && playing == null && !walkGoing && restLeft <= 0.0 && idleTicks <= 0 && hunterSteps <= 0 && !BatteryWaits && batteryLegs.Count == 0 && goalLegs.Count == 0) EndRecording(); // a walk is recorded step by step, as a play
    }

    void KeepFrame()
    {
        Texture2D picture = bigPicture != null ? bigPicture : textures[focusPanel >= 0 ? focusPanel : 0];
        if (picture == null) return;
        Recording r = rec;
        int w = picture.width, h = picture.height;
        if (r.frames > 0 && (w != r.width || h != r.height)) return; // another picture: a video has one size
        r.width = w;
        r.height = h;
        Color32[] pixels = picture.GetPixels32();
        string value = playValue.ToString(r.format, Inv);
        float now = Time.realtimeSinceStartup;
        if (r.frames == 0) // the first picture is the one of the play's first value: what the map was before does not count
        {
            r.codeAtStart = BuildCode();
            recordFirst = r.summaryAtStart = bigPicture != null && CellsShown ? CellSummary() : null;
        }
        r.values.Add(value);
        r.foots.Add(WalkOn && WalkLines() is string[] said ? string.Join(" | ", said) : "");
        r.stepMs.Add((now - r.lastAt) * 1000f);
        r.lastAt = now;
        string path = System.IO.Path.Combine(r.dir, $"frame_{r.frames:0000}.png");
        string line1 = $"{r.app} {System.DateTime.Now:yyyy-MM-dd HH:mm}", line2 = r.still ? r.source : $"{r.label} {value} ({r.source})";
        r.frames++;
        recordStatus = $"Recording {r.label}: {r.frames}";
        recordStatusAt = Time.unscaledTime;
        r.tail = r.tail.ContinueWith(_ =>
        {
            if (r.error != null) return;
            try
            {
                System.IO.Directory.CreateDirectory(r.dir);
                byte[] png = ImageConversion.EncodeArrayToPNG(WithStrip(pixels, w, h, line1, line2, out int high), GraphicsFormat.R8G8B8A8_UNorm, (uint)w, (uint)high);
                System.IO.File.WriteAllBytes(path, png);
            }
            catch (System.Exception e) { r.error = e.Message; }
        });
    }

    // The picture with a dark strip over it and two lines of text. Rows go up, as in a texture: the strip is the last rows.
    static Color32[] WithStrip(Color32[] pixels, int w, int h, string line1, string line2, out int high)
    {
        int scale = w >= 448 ? 2 : 1, strip = 2 * 7 * scale + 3 * scale;
        strip += (h + strip) & 1; // an even height, for the video
        high = h + strip;
        var all = new Color32[w * high];
        for (int i = 0; i < pixels.Length; i++) { Color32 c = pixels[i]; c.a = 255; all[i] = c; }
        var dark = new Color32(16, 18, 22, 255);
        for (int i = pixels.Length; i < all.Length; i++) all[i] = dark;
        DrawLabel(all, w, high, scale, scale, line1, scale);
        DrawLabel(all, w, high, scale, 8 * scale, line2, scale);
        return all;
    }

    void EndRecording()
    {
        Recording r = rec;
        rec = null;
        recordWant = false;
        string codeAtEnd = BuildCode(), summaryAtEnd = bigPicture != null && CellsShown ? CellSummary() : null;
        bool editor = Application.isEditor;
        if (r.frames == 0) { recordStatus = "Recording: no picture to keep."; recordStatusAt = Time.unscaledTime; return; }
        recordStatus = $"Recording {r.label}: saving {r.frames} pictures…";
        recordStatusAt = Time.unscaledTime;
        recordTail = r.tail.ContinueWith(_ =>
        {
            try
            {
                if (r.error != null) throw new System.Exception(r.error);
                var list = new System.Text.StringBuilder();
                for (int i = 0; i < r.frames; i++)
                    list.Append($"file 'frame_{i:0000}.png'\nduration {(i == r.frames - 1 ? 0.5f * RecordLastSeconds : RecordFrameSeconds).ToString("0.0##", Inv)}\n");
                // concat drops the duration of the last entry, so the last picture is given twice; the second one lasts as long as
                // the first (measured with ffmpeg 9: 0.75 + the repeat = 1.5 s), hence the half.
                list.Append($"file 'frame_{r.frames - 1:0000}.png'\n");
                System.IO.File.WriteAllText(System.IO.Path.Combine(r.dir, "list.txt"), list.ToString());

                var info = new System.Text.StringBuilder();
                info.AppendLine($"app: {r.app}");
                info.AppendLine($"date: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                info.AppendLine($"slider: {r.label}, from {r.min.ToString(r.format, Inv)} to {r.max.ToString(r.format, Inv)}");
                info.AppendLine($"picture: {r.source}, {r.width} x {r.height}");
                info.AppendLine($"frames: {r.frames} ({RecordFrameSeconds.ToString(Inv)} s each in the video, the last {RecordLastSeconds.ToString(Inv)} s)");
                info.AppendLine("code at the start: " + r.codeAtStart);
                if (r.summaryAtStart != null) info.AppendLine("at the start: " + r.summaryAtStart);
                info.AppendLine("code at the end: " + codeAtEnd);
                if (summaryAtEnd != null) info.AppendLine("at the end: " + summaryAtEnd);
                info.AppendLine("frame, value, ms since the one before, the foot of the window:");
                for (int i = 0; i < r.frames; i++) info.AppendLine($"{i:0000}, {r.values[i]}, {r.stepMs[i].ToString("0", Inv)}{(r.foots[i] == "" ? "" : ", " + r.foots[i])}");
                System.IO.File.WriteAllText(System.IO.Path.Combine(r.dir, "info.txt"), info.ToString());

                string video = editor ? JoinFrames(r.dir, r.name) : null;
                recordStatus = video != null ? $"Recorded {r.frames} pictures and the video:\n{video}" : $"Recorded {r.frames} pictures" + (editor ? " (no video: ffmpeg not found or failed)" : "") + $":\n{r.dir}";
            }
            catch (System.Exception e) { recordStatus = $"Recording not saved: {e.Message}"; }
            Debug.Log($"[NoiseLab] {recordStatus}");
        });
    }

    // The pictures of a folder into <name>.mp4 beside it, with the ffmpeg of the PATH. The path, or null. Only where there is one: a PC.
    static string JoinFrames(string dir, string name)
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        try
        {
            string video = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(dir), name + ".mp4");
            var start = new System.Diagnostics.ProcessStartInfo("ffmpeg",
                $"-y -loglevel error -f concat -safe 0 -i list.txt -vf \"fps=30,scale=trunc(iw/2)*2:trunc(ih/2)*2:flags=neighbor,format=yuv420p\" -c:v libx264 -crf 18 -movflags +faststart \"{video}\"")
            { WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true };
            using (var process = System.Diagnostics.Process.Start(start))
            {
                string errors = process.StandardError.ReadToEnd();
                process.WaitForExit();
                if (process.ExitCode != 0) { Debug.LogWarning($"[NoiseLab] ffmpeg: {errors}"); return null; }
            }
            return System.IO.File.Exists(video) ? video : null;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[NoiseLab] ffmpeg not run: {e.Message}");
            return null;
        }
#else
        return null;
#endif
    }

    // OnGUI, first: in the margin under everything, what the recording is doing; it goes away 12 s after the last news.
    void DrawRecordStatus(float width, float height)
    {
        string status = recordStatus;
        if (status != recordShown) { recordShown = status; recordStatusAt = Time.unscaledTime; } // the other thread writes it too
        if (string.IsNullOrEmpty(status) || rec == null && battery == null && Time.unscaledTime - recordStatusAt > 12f) return;
        GUI.Label(new Rect(4f, height - 17f, width - 8f, 18f), status.Replace('\n', ' '));
    }
}
