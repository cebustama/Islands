using System.Collections.Generic;
using UnityEngine;

// PL-14: what moves while one takes a step is seen moving. Asked for by Claudio on 2026-12-24: a guanaco that sees one «teleports» some cells away.
//
// - It did not: a step of one's own is from half a second to three of theirs, and in that time one runs several cells. The picture only had the end of it.
// - The rules are the same. In a game the animals are drawn over the picture and not in it, going cell by cell the way they went; a dotted
//   line stays for a moment. No picture is made again for it. In a recording or a battery they are in the picture, as before.
// - A stone thrown flies too, and what happened is told when it lands.
public partial class NoiseLab
{
    const float SlideEach = 0.06f, SlideMost = 0.45f, SlideStays = 0.9f; // s for each cell, at most, and that its dots stay

    sealed class Slide
    {
        readonly List<Vector2> way = new List<Vector2>(); // cells from the first
        double fromX, fromY;
        float began, lasts;

        // From where it is seen now: a step that comes before the last one has been seen goes on from there.
        public void Begin(double x, double y)
        {
            At(x, y, out double sx, out double sy);
            way.Clear();
            fromX = sx;
            fromY = sy;
            way.Add(Vector2.zero);
        }

        public void Add(double x, double y)
        {
            var to = new Vector2((float)(x - fromX), (float)(y - fromY));
            if (way.Count > 0 && (to - way[way.Count - 1]).sqrMagnitude > 1e-6f) way.Add(to);
        }

        public void Go()
        {
            began = Time.unscaledTime;
            lasts = Mathf.Min(SlideMost, SlideEach * (way.Count - 1));
        }

        // Where it is seen; x, y: where it is.
        public void At(double x, double y, out double sx, out double sy)
        {
            sx = x;
            sy = y;
            float part = lasts <= 0f ? 1f : (Time.unscaledTime - began) / lasts;
            if (way.Count < 2 || part >= 1f || way[way.Count - 1].sqrMagnitude > 90000f) return; // round the world: at once
            float at = Mathf.Max(0f, part) * (way.Count - 1);
            int i = (int)at;
            Vector2 p = Vector2.Lerp(way[i], way[i + 1], at - i);
            sx = fromX + p.x;
            sy = fromY + p.y;
        }

        public float Fades => way.Count < 4 ? 0f : Mathf.Clamp01(1f - (Time.unscaledTime - began - lasts) / SlideStays); // only of who has gone some cells
        public int Count => way.Count;
        public void Step(int i, out double x, out double y) { x = fromX + way[i].x; y = fromY + way[i].y; }
    }

    bool Slides => GameOn && battery == null && rec == null;

    void SlidesBegin() { foreach (Animal a in animals) a.slide.Begin(a.x, a.y); }
    void SlidesGo() { foreach (Animal a in animals) a.slide.Go(); }

    // ---- What was thrown

    (byte kind, double x0, double y0, double x1, double y1, float began, float lasts, long lands) flight;
    bool Flying => flight.lasts > 0f;

    // What falls in water: drops go up and rings go out; how large, by its weight. Then only what floats is there.
    (byte kind, long x, long y, float began, double clock) splash = (NoItem, 0L, 0L, 0f, 0.0);
    int flightWood;                               // the floater that is still in the air; 0 = none
    const float SplashLasts = 1.1f;               // s
    static readonly Color32 SplashColour = new Color32(0xE8, 0xF6, 0xFF, 255);

    void Fly1(byte kind, long x, long y, long lands)
    {
        splash = (fellWet ? kind : NoItem, x, y, Time.unscaledTime + (Slides ? 0.22f + 0.022f * (float)MetresTo(x, y) : 0f), driftClock);
        flightWood = fellWet && Items[kind].floats ? -floatersMine : 0;
        if (!Slides) return;
        flight = (kind, WalkX, WalkY, WalkX + EastOf(WalkX, x), y, Time.unscaledTime, 0.22f + 0.022f * (float)MetresTo(x, y), lands);
    }

    // Update: once it has landed, it is on the ground, and what happened is told.
    void FlightStep()
    {
        if (!Flying || Time.unscaledTime < flight.began + flight.lasts) return;
        flight = default;
        bigDirty = true;
    }

    // ---- Over the picture

    readonly Dictionary<(string, ulong, bool, Color32), Texture2D> sprites = new Dictionary<(string, ulong, bool, Color32), Texture2D>();

    // A sign of 8 × 8, or a mark of 3 × 5, with its dark rim, in four pixels for each dot.
    Texture2D Sprite(ulong sign, bool turned, string[] mark, Color32 colour)
    {
        var key = (mark == null ? "" : string.Join("/", mark), sign, turned, colour);
        if (sprites.TryGetValue(key, out Texture2D made) && made != null) return made;
        const int dot = 4, n = 10 * dot;
        var pixels = new Color32[n * n];
        if (mark == null) Glyph(pixels, n, n / 2, n / 2, sign, turned, dot, colour);
        else Mark(pixels, n, n / 2, n / 2 - 2 * dot, mark, dot, colour);
        for (int i = 0; i < pixels.Length; i++) if (pixels[i].r + pixels[i].g + pixels[i].b > 0) pixels[i].a = 255;
        made = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave };
        made.SetPixels32(pixels);
        made.Apply();
        return sprites[key] = made;
    }

    // A thin circle, white.
    Texture2D hoop;
    Texture2D Hoop
    {
        get
        {
            if (hoop != null) return hoop;
            const int n = 64;
            var pixels = new Color32[n * n];
            for (int i = 0; i < pixels.Length; i++)
            {
                float x = i % n + 0.5f - 0.5f * n, y = i / n + 0.5f - 0.5f * n, off = Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 28.5f);
                pixels[i] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(2.6f - off)));
            }
            hoop = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            hoop.SetPixels32(pixels);
            hoop.Apply();
            return hoop;
        }
    }

    void DrawSlides(Rect r)
    {
        if (!Slides || Event.current.type != EventType.Repaint || !WalkWindowReady) return;
        float unit = r.width / shownAcross, dot = Mathf.Max(r.width / 256f, unit / 8f);
        double left = closeX / WalkCell + shownI, low = closeY / WalkCell + shownJ;
        GUI.BeginGroup(r);
        Vector2 On(double x, double y) => new Vector2((float)(EastOf((long)left, (long)System.Math.Floor(x)) + x - System.Math.Floor(x) + 0.5) * unit, r.height - (float)(y - low + 0.5) * unit);
        void Put(Texture2D what, Vector2 at, float size, float a = 1f) => GUI.DrawTexture(new Rect(at.x - 5f * size, at.y - 5f * size, 10f * size, 10f * size), what, ScaleMode.StretchToFill, true, 0f, new Color(1f, 1f, 1f, a), 0f, 0f);
        foreach (Floater w in floaters)
        {
            if (Flying && w.id == flightWood) continue;
            w.slide.At(w.x, w.y, out double x, out double y);
            int k = WindowCell(w.x, w.y);
            if (k < 0 || viewShade != null && k < viewShade.Length && viewShade[k] > 0.35f * darkness) continue;
            Put(Sprite(0UL, false, StickMark, StickColour), On(x - 0.5, y - 0.5), dot, 0.9f);
        }
        if (animalsOn && (!AdventureOver || hunting))
            foreach (Animal a in animals)
            {
                if (!Shown(a)) continue;
                for (int s = 0; a.slide.Fades > 0f && s < a.slide.Count; s++)
                {
                    a.slide.Step(s, out double px, out double py);
                    Vector2 p = On(px, py);
                    DrawRect(new Rect(p.x - dot, p.y - dot, 2f * dot, 2f * dot), new Color(GuanacoColour.r / 255f, GuanacoColour.g / 255f, GuanacoColour.b / 255f, 0.55f * a.slide.Fades));
                }
                a.slide.At(a.x, a.y, out double x, out double y);
                Vector2 at = On(x, y);
                Put(Sprite(GuanacoGlyph, a.faceX < 0, null, GuanacoColour), at, dot);
                string[] mark = MarkOf(a);
                if (mark == null) continue;
                Put(Sprite(0UL, false, mark, a.does == Stunned ? HearBlue : SeeYellow), at - new Vector2(0f, 11f * dot), dot);
                if (mark != StunMark)
                    for (int s = 0; s < 3; s++)
                        if ((a.ofYou.with >> s & 1) != 0)
                        {
                            var pip = new Rect(at.x + (4 * s - 5) * dot, at.y - 17f * dot, 2f * dot, 2f * dot);
                            DrawRect(new Rect(pip.x - 0.6f * dot, pip.y - 0.6f * dot, 3.2f * dot, 3.2f * dot), SignDark);
                            DrawRect(pip, s == 0 ? SeeYellow : s == 1 ? HearBlue : SmellOrange);
                        }
            }
        float since = Time.unscaledTime - splash.began;
        if (splash.kind != NoItem && since >= 0f && since < SplashLasts)
        {
            Vector2 at = On(splash.x, splash.y);
            float part = since / SplashLasts, heavy = 0.7f + 0.8f * (float)Items[splash.kind].kilos;
            for (int ring = 0; ring < 3; ring++)
            {
                float into = part * 1.5f - 0.25f * ring;
                if (into <= 0f || into >= 1f) continue;
                float wide = heavy * (0.6f + 2.6f * into) * unit, fades = (1f - into) * 0.9f;
                GUI.DrawTexture(new Rect(at.x - wide, at.y - wide, 2f * wide, 2f * wide), Hoop, ScaleMode.StretchToFill, true, 0f, new Color(SplashColour.r / 255f, SplashColour.g / 255f, SplashColour.b / 255f, fades), 0f, 0f);
            }
            for (int drop = 0; drop < 7 && part < 0.5f; drop++) // up and out, and down again
            {
                float into = 2f * part, turn = 0.9f * drop, out1 = heavy * (0.5f + 0.12f * drop) * into * unit, up = heavy * (1.6f + 0.25f * (drop % 3)) * 4f * into * (1f - into) * unit;
                DrawRect(new Rect(at.x + out1 * Mathf.Cos(turn * 2f) - dot, at.y - up + 0.4f * out1 * Mathf.Sin(turn * 2f) - dot, 2f * dot, 2f * dot), new Color(SplashColour.r / 255f, SplashColour.g / 255f, SplashColour.b / 255f, 1f - 0.5f * into));
            }
        }
        if (Near >= 2 && !AdventureOver) // what is in the hands, beside one: NoiseLab.Equip
        {
            Vector2 me = On(WalkX, WalkY);
            for (int h = 0; h < 2; h++)
            {
                byte holds = h == 0 ? Left : Right;
                if (holds == NoItem) continue;
                Put(holds == TorchHand ? Sprite(0UL, false, TorchMark, TorchColour) : Sprite(0UL, false, ItemMarks[holds], ItemColours[holds]), me + new Vector2((h == 0 ? -0.55f : 0.55f) * unit, 0.1f * unit), 0.6f * dot);
            }
        }
        if (Flying)
        {
            float part = Mathf.Clamp01((Time.unscaledTime - flight.began) / flight.lasts);
            Vector2 at = On(flight.x0 + part * (flight.x1 - flight.x0), flight.y0 + part * (flight.y1 - flight.y0));
            DrawRect(new Rect(at.x - dot, at.y - dot, 2f * dot, 2f * dot), new Color(0f, 0f, 0f, 0.5f)); // its shadow
            Put(Sprite(0UL, false, ItemMarks[flight.kind], ItemColours[flight.kind]), at - new Vector2(0f, 4f * part * (1f - part) * 2.2f * unit), dot);
        }
        GUI.EndGroup();
    }
}
