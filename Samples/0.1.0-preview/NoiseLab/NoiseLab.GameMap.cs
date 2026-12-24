using System.Collections.Generic;
using UnityEngine;

// PL-14: the map of a game. Asked for by Claudio on 2026-12-23: the way walked, where the goal lies, and a choice of zoom.
//
// - Five zooms: 1.2, 5, 20 and 78 km around, which are pictures of the tools without signs, and the whole planet (NoiseLab.Game).
// - Each is made the first time it is asked for, and kept while one stays by its middle: walking off it, it is made again around one.
// - The way walked, the start, the walker and the point of the goal are painted over a copy each time the map opens.
// - Of the goal only which way it lies, not where it is.
// - Making a picture leaves the arrays of the window as those of the map: the window is made again at once, out of its tiles. The time
//   stands still meanwhile, so the game is the same with the map opened or not.
public partial class NoiseLab
{
    static readonly float[] MapScales = { CloserScale, CloseScale, ClosestScale, NearestScale, PlanetScale };
    static readonly string[] MapScaleNames = { "1,2 km", "5 km", "20 km", "80 km", "Planeta" };
    const int MapPlanet = 4;
    const double MapMiddle = 0.25;                 // of its width: how far from its middle one may be before it is made again

    sealed class GameMap
    {
        public Color32[] pixels;                   // with nothing over it
        public Texture2D picture;
        public string key;
        public double left, low;                   // views, of its lower left corner
        public int wide;
        public float ms;
    }

    readonly GameMap[] gameMaps = new GameMap[MapPlanet];
    int gameZoom;
    bool gameMapPaint, gameMapSaid;                // it has to be painted; the screen has told that it is being made
    readonly List<long> gameTrack = new List<long>(); // x, y of each cell one has been on

    void DropGameMaps()
    {
        for (int z = 0; z < gameMaps.Length; z++)
        {
            if (gameMaps[z]?.picture != null) Destroy(gameMaps[z].picture);
            gameMaps[z] = null;
        }
        gameTrack.Clear();
    }

    // Update: where one has been. A cell is a picture of the window, so none is missed.
    void TrackGame()
    {
        if (!GameOn || !adventure || adventureAsked != 0) return;
        int n = gameTrack.Count;
        if (n >= 2 && gameTrack[n - 2] == WalkX && gameTrack[n - 1] == WalkY) return;
        gameTrack.Add(WalkX);
        gameTrack.Add(WalkY);
    }

    void ZoomGameMap(int zoom)
    {
        gameZoom = zoom;
        gameMapPaint = zoom != MapPlanet;
        gameMapSaid = false;
    }

    // Shares of a map's width, from its lower left corner; x the short way round the planet.
    static void OnMap(GameMap m, float scale, long cellX, long cellY, out double x, out double y)
    {
        double dx = (cellX + 0.5) * WalkCell / UnitsPerView - m.left - 0.5 * scale;
        dx -= PlanetPeriod * System.Math.Floor(dx / PlanetPeriod + 0.5);
        x = dx / scale + 0.5;
        y = ((cellY + 0.5) * WalkCell / UnitsPerView - LatitudeSpan - m.low) / scale;
    }

    bool GameMapFits(GameMap m, float scale)
    {
        if (m == null || m.key != CellTileKey()) return false;
        OnMap(m, scale, WalkX, WalkY, out double x, out double y);
        return System.Math.Abs(x - 0.5) <= MapMiddle && System.Math.Abs(y - 0.5) <= MapMiddle;
    }

    // Update, with the map open.
    void GameMapStep()
    {
        if (!gameMapPaint || dirty || bigPicture == null) return;
        float scale = MapScales[gameZoom];
        GameMap m = gameMaps[gameZoom];
        if (!GameMapFits(m, scale))
        {
            if (!gameMapSaid) return; // first the screen says that it is coming
            if (m?.picture != null) Destroy(m.picture);
            gameMaps[gameZoom] = m = MakeGameMap(scale);
        }
        gameMapPaint = false;
        PaintGameMap(m, scale);
    }

    GameMap MakeGameMap(float scale)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        Texture2D window = bigPicture;
        int keepGlyphs = cellGlyphs;
        float keepFlecks = flecks, keepWood = driftwood;
        long keepX = ViewX, keepY = ViewY;
        var m = new GameMap { key = CellTileKey() };
        bigPicture = null; // a texture of its own
        try
        {
            cellGlyphs = 0;
            flecks = driftwood = 0f; // nothing afloat on a map
            MakeBigPicture(scale);
            m.picture = bigPicture;
            m.pixels = bigPicture.GetPixels32();
            m.wide = bigPicture.width;
            m.left = CloseOn ? closeX / (double)UnitsPerView : bigOrigin.x;
            m.low = CloseOn ? closeY / (double)UnitsPerView - LatitudeSpan : bigOrigin.y;
        }
        finally
        {
            bigPicture = window;
            cellGlyphs = keepGlyphs;
            flecks = keepFlecks;
            driftwood = keepWood;
            SetView(keepX, keepY);
            MakeBigPicture(WalkScale); // the arrays are the window's again
            bigDirty = false;
        }
        m.picture.filterMode = FilterMode.Bilinear;
        m.ms = (float)watch.Elapsed.TotalMilliseconds;
        return m;
    }

    static readonly Color32 TrackColour = new Color32(0xFF, 0xF4, 0xE0, 255), MapDark = new Color32(20, 16, 8, 255);

    void PaintGameMap(GameMap m, float scale)
    {
        int wide = m.wide;
        var pixels = (Color32[])m.pixels.Clone();
        void Put(int x, int y, Color32 c, float a) { if (x >= 0 && y >= 0 && x < wide && y < wide) pixels[y * wide + x] = Color32.Lerp(m.pixels[y * wide + x], c, a); }
        void Disc(double cx, double cy, double radius, Color32 c, float a)
        {
            for (int y = (int)(cy - radius); y <= (int)(cy + radius) + 1; y++)
                for (int x = (int)(cx - radius); x <= (int)(cx + radius) + 1; x++)
                    if ((x + 0.5 - cx) * (x + 0.5 - cx) + (y + 0.5 - cy) * (y + 0.5 - cy) <= radius * radius) Put(x, y, c, a);
        }
        int count = gameTrack.Count / 2;
        var at = new Vector2[count];
        for (int p = 0; p < count; p++)
        {
            OnMap(m, scale, gameTrack[2 * p], gameTrack[2 * p + 1], out double x, out double y);
            at[p] = new Vector2((float)x * wide, (float)y * wide);
        }
        for (int pass = 0; pass < 2; pass++) // its dark rim first, to be seen over snow and over forest
        {
            Vector2 last = new Vector2(-1e6f, -1e6f);
            foreach (Vector2 p in at)
            {
                if ((p - last).sqrMagnitude < 0.5f) continue; // a cell is under a pixel in most of them
                last = p;
                Disc(p.x, p.y, pass == 0 ? 2.2 : 1.2, pass == 0 ? MapDark : TrackColour, pass == 0 ? 0.6f : 1f);
            }
        }
        if (count > 0) // the start: a ring
        {
            Disc(at[0].x, at[0].y, 5.5, MapDark, 0.8f);
            Disc(at[0].x, at[0].y, 4.2, TrackColour, 1f);
            Disc(at[0].x, at[0].y, 2.2, MapDark, 1f);
        }
        OnMap(m, scale, WalkX, WalkY, out double mx, out double my);
        mx *= wide;
        my *= wide;
        Disc(mx, my, 6.5, MapDark, 0.9f);
        Disc(mx, my, 5.0, new Color32(255, 255, 255, 255), 1f);
        if (gameZoom == 0) // from so far one sees the birds and not their shadows (Claudio, 2026-12-24)
            foreach (Place p in System.Linq.Enumerable.Concat(places, condorsFar))
            {
                if (!CondorsOver(p) || !p.signalled && !p.found) continue;
                OnMap(m, scale, p.x, p.y, out double bx, out double by);
                for (int b = 0; b < 3; b++)
                {
                    double turn = 2.0 * System.Math.PI * (b / 3.0 + 0.1), cos = HourRule.Cosine(turn), sin = HourRule.Sine(turn);
                    Bird(pixels, wide, (bx + 0.022 * cos) * wide, (by + 0.022 * sin) * wide, -sin, cos, 0.03 * wide, false);
                }
            }
        if (storyOn && goalSet)
        {
            OnMap(m, scale, goalX, goalY, out double ax, out double ay);
            double radius = System.Math.Max(7.0, StoryRadius * (double)WalkCell / UnitsPerView / scale * wide);
            if (ax > 0.0 && ay > 0.0 && ax < 1.0 && ay < 1.0) DrawStoryArea(pixels, wide, ax * wide, ay * wide, radius, 1f); else GoalPoint(mx, my);
        }
        else if (goalSet && !GoalHere) GoalPoint(mx, my);
        m.picture.SetPixels32(pixels);
        m.picture.Apply();

        void GoalPoint(double x0, double y0)
        {
            double dx = EastOf(WalkX, goalX), dy = goalY - WalkY, length = System.Math.Sqrt(dx * dx + dy * dy), size = wide / 48.0;
            dx /= length;
            dy /= length;
            double cx = x0 + 2.2 * size * dx, cy = y0 + 2.2 * size * dy;
            int reach = (int)(1.5 * size) + 2;
            for (int y = -reach; y <= reach; y++)
                for (int x = -reach; x <= reach; x++)
                {
                    double along = x * dx + y * dy, off = System.Math.Abs(-x * dy + y * dx);
                    bool In(double more) => along <= size + more && off <= 0.62 * (size - along) + more && along >= -0.8 * size + 0.55 * (size - off) - more; // as DrawGoal
                    if (In(0.0)) Put((int)cx + x, (int)cy + y, GoalGold, 1f);
                    else if (In(1.5)) Put((int)cx + x, (int)cy + y, MapDark, 0.8f);
                }
        }
    }

    // Over the window. The planet has its own (NoiseLab.Game.DrawPlanetMap).
    void DrawGameMap(Rect r)
    {
        if (gameZoom == MapPlanet) { DrawPlanetMap(r); return; }
        GameMap m = gameMaps[gameZoom];
        if (gameMapPaint || m == null)
        {
            DrawRect(r, new Color(GameInk.r, GameInk.g, GameInk.b, 0.88f));
            Tell(r, "Dibujando el mapa…", gameText, Color.white);
            if (Event.current.type == EventType.Repaint) gameMapSaid = true;
            return;
        }
        GUI.DrawTexture(r, m.picture);
        Outline(r, GameLine);
    }

    const string MapMetresKey = "NoiseLab.mapMetres";

    // Whether the map also says how far the goal is: chosen there, and kept on this device. On as the app opens (Claudio, 2026-12-23).
    bool MapMetres
    {
        get => PlayerPrefs.GetInt(MapMetresKey, 1) != 0;
        set { PlayerPrefs.SetInt(MapMetresKey, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    string GameMapSays() => storyOn ? !goalSet ? "" : InStoryArea ? "Estás en la zona: el lugar está cerca" : $"El siguiente lugar está al {Towards(EastOf(WalkX, goalX), goalY - WalkY)}" + (MapMetres ? $", a unos {System.Math.Max(10.0, 10.0 * System.Math.Round(GoalDistance / 10.0)):0} m." : ".")
        : !goalSet || GoalHere ? "" : $"Tu destino está al {Towards(EastOf(WalkX, goalX), goalY - WalkY)}" + (MapMetres ? $", a {GoalDistance:0} m en línea recta." : ".");

    string GameMapSummary()
    {
        var says = new List<string>();
        for (int z = 0; z < gameMaps.Length; z++) if (gameMaps[z] != null) says.Add($"{MapScaleNames[z]} {gameMaps[z].ms:0} ms");
        return $"maps: {(says.Count == 0 ? "none made" : string.Join(", ", says))}; {gameTrack.Count / 2} cells of the way walked";
    }
}
