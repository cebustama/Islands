using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// PL-14: a photo and a film of the world alone. Asked for by Claudio on 2026-12-26, after playing 0.14.41: a button for each, without the interface,
// kept where they can be fetched from the PC. Notes: Documentation~/research/2026-12-26-feedback-0.14.41.md.
//
// - What is kept is the world and who walks in it: no arrow, circle, wind, strength, marks over the animals, dots of the way nor frame.
// - How: while one of them is on, the picture of the window is painted twice, the second time without those signs (cleanDraw). In the repaint of the
//   screen that one goes first with what moves over it, is read back, and the one of the game is drawn on top: who plays never sees the other.
// - Where: <outputs>/capturas/<date>_<time>.png or .avi, with a .txt that says the version, the code and the story. On the PC,
//   _comun/remoto/traer_capturas.py brings them and makes an mp4 of each film.
// - A film is a JPG for each picture in one AVI, 15 a second: no encoder is needed, and one cut short can still be read. The files are written in another
//   thread; if the phone does not keep up, a picture is repeated and none waits.
public partial class NoiseLab
{
    const float FilmRate = 15f, FilmMost = 300f;   // pictures and seconds
    const int FilmWaits = 6;                       // pictures that may be waiting to be written
    const long FilmBytes = 900L * 1024 * 1024;

    sealed class Film
    {
        public string path;
        public int w, h, frames;
        public float began, due, last;
        public byte[] jpg;
        public int waiting;
        public FileStream file;
        public readonly System.Collections.Generic.List<(int at, int size)> index = new System.Collections.Generic.List<(int, int)>();
        public Task tail = Task.CompletedTask;
        public volatile string error;
    }

    bool photoAsked, cleanDraw, cleanReady;
    Film film;
    Color32[] cleanPixels;
    Texture2D cleanPicture, filmRead;
    float flashAt = -10f;
    bool CleanWanted => !cleanDraw && GameOn && (photoAsked || film != null);

    static string CapturesDir() => Path.Combine(OutputsDir(), "capturas");

    // From WalkSigns, before anything is drawn on it.
    void CleanPicture(Color32[] pixels, double clock)
    {
        if (cleanPixels == null || cleanPixels.Length != pixels.Length) cleanPixels = new Color32[pixels.Length];
        System.Array.Copy(pixels, cleanPixels, pixels.Length);
        cleanDraw = true;
        try { WalkSigns(cleanPixels, clock); } finally { cleanDraw = false; }
        if (cleanPicture != null && cleanPicture.width != WalkPixels) { Destroy(cleanPicture); cleanPicture = null; }
        if (cleanPicture == null) cleanPicture = new Texture2D(WalkPixels, WalkPixels, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave };
        cleanPicture.SetPixels32(cleanPixels);
        cleanPicture.Apply();
        cleanReady = true;
    }

    // From DrawGame, before the picture.
    void FilmStep(Rect r)
    {
        if (Event.current.type != EventType.Repaint || !CleanWanted || !cleanReady || cleanPicture == null || gameMapOpen) return;
        float now = Time.unscaledTime;
        bool frame = film != null && now >= film.due;
        if (!photoAsked && !frame) return;
        DrawRect(r, Color.black);
        GUI.DrawTexture(r, cleanPicture);
        cleanDraw = true;
        try { DrawSlides(r); } finally { cleanDraw = false; }
        Vector3 a = GUI.matrix.MultiplyPoint3x4(new Vector3(r.xMin, r.yMin)), b = GUI.matrix.MultiplyPoint3x4(new Vector3(r.xMax, r.yMax));
        int x0 = Mathf.Clamp(Mathf.CeilToInt(a.x), 0, Screen.width - 2), x1 = Mathf.Clamp(Mathf.FloorToInt(b.x), x0 + 2, Screen.width), y0 = Mathf.Clamp(Mathf.CeilToInt(Screen.height - b.y), 0, Screen.height - 2), y1 = Mathf.Clamp(Mathf.FloorToInt(Screen.height - a.y), y0 + 2, Screen.height);
        int w = x1 - x0 & ~1, h = y1 - y0 & ~1; // even, for the video
        if (filmRead == null || filmRead.width != w || filmRead.height != h) { if (filmRead != null) Destroy(filmRead); filmRead = new Texture2D(w, h, TextureFormat.RGB24, false) { hideFlags = HideFlags.HideAndDontSave }; }
        filmRead.ReadPixels(new Rect(x0, y0, w, h), 0, 0, false);
        byte[] raw = filmRead.GetRawTextureData();
        DrawRect(r, GameInk);
        if (frame) KeepFilm(raw, w, h, now);
        if (photoAsked) KeepPhoto(raw, w, h);
    }

    string CaptureName() => Path.Combine(CapturesDir(), System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", Inv));
    string CaptureSays() => $"{Application.productName} {Application.version}\n{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}\ncode: {BuildCode()}\n{AdventureSummary()}\n{StorySummary()}\n{BodySummary()}\ncell {WalkX}, {WalkY}; zoom {walkNear}; view {ViewNamesEs[groundView]}\n";

    void KeepPhoto(byte[] raw, int w, int h)
    {
        photoAsked = false;
        flashAt = Time.unscaledTime;
        string path = CaptureName(), says = CaptureSays();
        Task.Run(() =>
        {
            try
            {
                Directory.CreateDirectory(CapturesDirOf(path));
                File.WriteAllBytes(path + ".png", ImageConversion.EncodeArrayToPNG(raw, GraphicsFormat.R8G8B8_SRGB, (uint)w, (uint)h));
                File.WriteAllText(path + ".txt", says);
                Debug.Log("[NoiseLab] photo: " + path + ".png");
            }
            catch (System.Exception e) { Debug.Log("[NoiseLab] photo not kept: " + e.Message); }
        });
        CaptureTold("the photo is kept");
    }

    static string CapturesDirOf(string path) => Path.GetDirectoryName(path); // the other thread may not ask Unity for it

    void CaptureTold(string note)
    {
        walkNote = noticeSaid = note;
        noticeAt = Time.unscaledTime;
    }

    // ---- The film

    void FilmStart()
    {
        if (film != null) return;
        float now = Time.unscaledTime;
        string path = CaptureName();
        try
        {
            Directory.CreateDirectory(CapturesDir());
            File.WriteAllText(path + ".txt", CaptureSays());
            film = new Film { path = path + ".avi", began = now, last = now, due = now, file = new FileStream(path + ".avi", FileMode.Create, FileAccess.ReadWrite) };
        }
        catch (System.Exception e) { Debug.Log("[NoiseLab] film not begun: " + e.Message); CaptureTold("the film could not be kept"); return; }
        cleanReady = false;
        bigDirty = true;
    }

    void KeepFilm(byte[] raw, int w, int h, float now)
    {
        Film f = film;
        if (f.w == 0) { f.w = w; f.h = h; }
        if (f.w != w || f.h != h || f.error != null || now - f.began > FilmMost || f.frames > 0 && f.file.Position > FilmBytes) { FilmEnd(); return; } // the screen was turned, or it is enough
        int times = f.frames == 0 ? 1 : Mathf.Clamp(Mathf.RoundToInt((now - f.began) * FilmRate) + 1 - f.frames, 0, (int)FilmRate); // the map open, or a hitch: at most a second of it
        if (times == (int)FilmRate) f.began = now - (f.frames + times - 1) / FilmRate;
        f.due = f.began + (f.frames + Mathf.Max(1, times)) / FilmRate;
        if (times == 0) return;
        f.frames += times;
        bool skips = Volatile.Read(ref f.waiting) >= FilmWaits;
        if (!skips) Interlocked.Increment(ref f.waiting);
        f.tail = f.tail.ContinueWith(_ =>
        {
            try
            {
                if (f.error != null) return;
                if (!skips) f.jpg = ImageConversion.EncodeArrayToJPG(raw, GraphicsFormat.R8G8B8_SRGB, (uint)w, (uint)h, 0, 92);
                if (f.file.Position == 0) AviHead(f);
                for (int t = 0; t < times; t++) AviFrame(f);
            }
            catch (System.Exception e) { f.error = e.Message; }
            finally { if (!skips) Interlocked.Decrement(ref f.waiting); }
        });
    }

    void FilmEnd()
    {
        Film f = film;
        if (f == null) return;
        film = null;
        f.tail = f.tail.ContinueWith(_ =>
        {
            try { if (f.index.Count > 0) AviEnd(f); }
            catch (System.Exception e) { f.error = e.Message; }
            f.file.Dispose();
            Debug.Log($"[NoiseLab] film: {f.path}, {f.index.Count} pictures{(f.error != null ? ", " + f.error : "")}");
        });
        CaptureTold(f.error == null ? "the film is kept" : "the film could not be kept");
    }

    void OnApplicationPause(bool paused)
    {
        if (!paused || film == null) return;
        Film f = film;
        FilmEnd();
        f.tail.Wait(3000); // the system may not come back to it
    }

    // ---- An AVI of JPGs (RIFF): a head, the pictures and where each one is. The sizes are written at the end

    const int AviMovi = 220;                       // where «movi» is, from which the index counts

    static void Four(Stream s, string name) { foreach (char c in name) s.WriteByte((byte)c); }
    static void Whole(Stream s, params int[] many) { foreach (int n in many) for (int b = 0; b < 32; b += 8) s.WriteByte((byte)(n >> b)); }

    static void AviHead(Film f)
    {
        Stream s = f.file;
        int rate = (int)FilmRate;
        Four(s, "RIFF"); Whole(s, 0); Four(s, "AVI ");
        Four(s, "LIST"); Whole(s, 192); Four(s, "hdrl");
        Four(s, "avih"); Whole(s, 56, 1000000 / rate, 0, 0, 0x10, 0, 0, 1, 0, f.w, f.h, 0, 0, 0, 0);
        Four(s, "LIST"); Whole(s, 116); Four(s, "strl");
        Four(s, "strh"); Whole(s, 56); Four(s, "vidsMJPG"); Whole(s, 0, 0, 0, 1, rate, 0, 0, 0, -1, 0, 0, f.h << 16 | f.w);
        Four(s, "strf"); Whole(s, 40, 40, f.w, f.h, 24 << 16 | 1); Four(s, "MJPG"); Whole(s, 3 * f.w * f.h, 0, 0, 0, 0);
        Four(s, "LIST"); Whole(s, 0); Four(s, "movi");
    }

    static void AviFrame(Film f)
    {
        if (f.jpg == null) return;
        f.index.Add(((int)f.file.Position - AviMovi, f.jpg.Length));
        Four(f.file, "00dc"); Whole(f.file, f.jpg.Length);
        f.file.Write(f.jpg, 0, f.jpg.Length);
        if ((f.jpg.Length & 1) != 0) f.file.WriteByte(0);
    }

    static void AviEnd(Film f)
    {
        Stream s = f.file;
        int ends = (int)s.Position;
        Four(s, "idx1"); Whole(s, 16 * f.index.Count);
        foreach ((int at, int size) in f.index) { Four(s, "00dc"); Whole(s, 0x10, at, size); }
        int all = (int)s.Position;
        void At(int where, int n) { s.Position = where; Whole(s, n); }
        At(4, all - 8);
        At(48, f.index.Count);                     // avih, its pictures
        At(140, f.index.Count);                    // strh, its length
        At(AviMovi - 4, ends - AviMovi);
        s.Position = all;
    }

    // ---- The two buttons, over the picture at its right, as the tab of the data at its left

    void FilmButtons(Rect r, bool can)
    {
        const float high = 26f, wide = 62f;
        bool outside = r.y >= high + 4f;
        float y = outside ? r.y - high + 1f : r.y;
        if (Event.current.type == EventType.Repaint && Time.unscaledTime - flashAt < 0.18f) DrawRect(r, new Color(1f, 1f, 1f, 0.7f * (1f - (Time.unscaledTime - flashAt) / 0.18f)));
        Rect photo = new Rect(r.xMax - 2f * wide - 4f, y, wide, high), roll = new Rect(r.xMax - wide, y, wide, high);
        if (!outside) { DrawRect(photo, new Color(GameInk.r, GameInk.g, GameInk.b, 0.62f)); DrawRect(roll, new Color(GameInk.r, GameInk.g, GameInk.b, 0.62f)); }
        if (GameButton(photo, "Foto", false, can && !photoAsked, false, true)) { photoAsked = true; cleanReady = false; bigDirty = true; }
        if (film == null) { if (GameButton(roll, "Grabar", false, can, false, true)) FilmStart(); return; }
        int seconds = (int)(film.frames / FilmRate);
        bool stops = GameButton(roll, "", false, true, false, true);
        Outline(roll, NoRed);
        Tell(roll, $"■ {seconds / 60}:{seconds % 60:00}", gameSmall, NoRed);
        if (stops) FilmEnd();
    }
}
