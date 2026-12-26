using UnityEngine;

// PL-14: the planet of Home, closer and by its layers. Asked for by Claudio on 2026-12-26, after playing 0.14.36: to go from one layer of the world to another
// there, at least the interesting ones, and the first three or four jumps of zoom.
//
// - The whole planet with its biomes is still the picture of NoiseLab.Game. Anything else is made when it is asked for, one picture, and it says so first.
// - Closer, the pictures are the square ones of the tools: here the middle half of one is seen, so that a map is always twice as wide as it is high.
// - Biomes, heights, warmth and rain come from one same picture of the tools; the plates and the currents are pictures of theirs.
// - A tap still chooses where to begin, the finer the closer. A drag moves the map, and it is made again when the finger lifts.
public partial class NoiseLab
{
    static readonly float[] HomeScales = { PlanetScale, 8f, 2f, NearScale, NearestScale }; // views: 40,000, 10,000, 2,500, 313 and 78 km
    static readonly string[] HomeWides = { "40 000", "10 000", "2500", "310", "78" };
    static readonly string[] HomeLayers = { "Biomas", "Relieve", "Calor", "Lluvia", "Placas", "Mar" };
    static readonly string[] HomeLayerSays =
    {
        "Biomas y ríos, como se ven al jugar.",
        "Relieve: verde lo bajo, pardo lo alto y blanco las cumbres.",
        "Calor medio del año: violeta, bajo cero; verde, templado; rojo, sobre 25 °C.",
        "Lluvia: ocre lo seco, verde lo húmedo y azul lo empapado.",
        "Placas: donde chocan se levantan las cordilleras.",
        "Mar: las corrientes que reparten el calor.",
    };
    const int LayerHeights = 1, LayerWarmth = 2, LayerRain = 3, LayerPlates = 4, LayerSea = 5;

    int homeLayer, homeZoom;
    double homeX, homeY = LatitudeSpan;          // views from the first meridian and from the south pole, of the middle of a closer map
    Texture2D homeMap;
    string homeMapKey = "";
    double homeLeft, homeLow, homeWide;          // views, of what is seen of it
    bool homeTold;                               // the screen says that it is being made
    bool homeDown;                               // the finger went down on the map
    Vector2 homeFrom, homeDrag;                  // where; how far it has gone
    float homeMs;

    bool HomePlain => homeLayer == 0 && homeZoom == 0;
    string HomeWants => $"{planetMapKey}|{homeLayer}|{homeZoom}|{(homeZoom == 0 ? "" : $"{F((float)homeX)}|{F((float)homeY)}")}";
    bool HomeReady => HomePlain || homeMap != null && homeMapKey == HomeWants;

    // Update, on Home, once the planet is made.
    void HomeMapStep()
    {
        if (HomeReady || !homeTold || planetMap == null || bigPicture != null || adventureAsked != 0) return;
        homeTold = false;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        BigColour colour = bigColour;
        float wanted = bigWanted, scale = bigScale, zoom = HomeScales[homeZoom];
        long keepX = ViewX, keepY = ViewY;
        int glyphs = cellGlyphs;
        bool walked = walking;
        try
        {
            cellGlyphs = 0;
            walking = false;
            bigColour = homeLayer == LayerPlates ? BigColour.Plates : homeLayer == LayerSea ? BigColour.Speed : BigColour.Rivers;
            if (homeZoom > 0) SetView((long)System.Math.Round((homeX - 0.5) * UnitsPerView), (long)System.Math.Round((homeY - 0.5) * UnitsPerView));
            MakeBigPicture(zoom);
            if (homeMap != null) Destroy(homeMap);
            homeMap = bigPicture;
            if (homeLayer < LayerPlates) PaintHome();
            homeWide = zoom;
            homeLeft = bigOrigin.x;
            homeLow = bigOrigin.y + LatitudeSpan + (homeZoom == 0 ? 0.0 : 0.25 * zoom);
            homeMap.wrapMode = TextureWrapMode.Clamp;
        }
        finally
        {
            bigPicture = null;
            bigColour = colour;
            bigWanted = wanted;
            bigScale = scale;
            cellGlyphs = glyphs;
            walking = walked;
            if (homeZoom > 0) SetView(keepX, keepY);
            bigDirty = false;
        }
        homeMapKey = HomeWants;
        homeMs = (float)watch.Elapsed.TotalMilliseconds;
        Debug.Log($"Home map: {HomeLayers[homeLayer]} at {zoom} views in {homeMs:0} ms");
    }

    static readonly Color32[] HeightRamp = { Hex("4E8A54"), Hex("A8B06A"), Hex("B08A58"), Hex("8A6450"), Hex("F4F4F4") }, WarmthRamp = { Hex("E6DCF4"), Hex("7A64B8"), Hex("4C9A8C"), Hex("9CC05A"), Hex("F0C04A"), Hex("D2502E") }, RainRamp = { Hex("D8B070"), Hex("C8C478"), Hex("6AA85A"), Hex("2E7A6A"), Hex("24509A") };

    static Color32 OnRamp(Color32[] ramp, float at)
    {
        at = Mathf.Clamp01(at) * (ramp.Length - 1);
        int i = Mathf.Min((int)at, ramp.Length - 2);
        return Color32.Lerp(ramp[i], ramp[i + 1], at - i);
    }

    // The sea as on the planet of Home; the land, by its layer, with the light of its slopes from the north-west.
    void PaintHome()
    {
        int wide = homeMap.width, high = homeMap.height;
        Color32[] pixels = homeMap.GetPixels32();
        float[] raised = bigHeights, warm = bigTemp, rain = bigMoist;
        if (raised == null || raised.Length != pixels.Length) return;
        float steep = homeZoom == 0 ? 10f : 10f * Mathf.Sqrt(PlanetScale / HomeScales[homeZoom]);
        for (int i = 0; i < pixels.Length; i++)
        {
            if (raised[i] < threshold) { if (homeZoom < 3 || homeLayer > 0) pixels[i] = Color32.Lerp(MapShallow, MapDeep, Mathf.Clamp01((threshold - raised[i]) * 1.6f)); continue; } // from close, the sea of the biomes is already the map's
            if (homeLayer == 0) continue;
            Color32 c = homeLayer == LayerHeights ? OnRamp(HeightRamp, Mathf.Pow(Mathf.Clamp01((float)((raised[i] - threshold) * MetresPerHeight / 7000.0)), 0.7f))
                : homeLayer == LayerWarmth ? warm != null && warm.Length == pixels.Length ? OnRamp(WarmthRamp, (float)(Celsius(warm[i]) + 15.0) / 45f) : pixels[i]
                : rain != null && rain.Length == pixels.Length ? OnRamp(RainRamp, rain[i]) : pixels[i];
            int x = i % wide, y = i / wide;
            float light = 1f + steep * (raised[y * wide + Mathf.Min(x + 1, wide - 1)] - raised[y * wide + Mathf.Max(x - 1, 0)] - raised[Mathf.Min(y + 1, high - 1) * wide + x] + raised[Mathf.Max(y - 1, 0) * wide + x]);
            pixels[i] = Times(c, Mathf.Clamp(light, 0.65f, 1.3f));
        }
        homeMap.SetPixels32(pixels);
        homeMap.Apply();
    }

    // Views of the point of the map under a finger, and back.
    void HomePoint(Rect map, Vector2 at, out double vx, out double vy)
    {
        HomeEdges(out double left, out double low, out double wide);
        vx = left + (at.x - map.x) / map.width * wide;
        vy = low + (map.yMax - at.y) / map.height * 0.5 * wide;
    }

    void HomeEdges(out double left, out double low, out double wide)
    {
        bool plain = homeMap == null || HomePlain;
        left = plain ? planetMapLeft : homeLeft;
        low = plain ? 0.0 : homeLow;
        wide = plain ? PlanetScale : homeWide;
    }

    // The map, its zoom, and the finger on it. free: nothing else is going on.
    void DrawHomeMap(Rect map, bool free)
    {
        if (planetMap == null) { if (RiversAvailable) Tell(map, "…", gameTitle, new Color(1f, 1f, 1f, 0.4f)); Outline(map, GameLine); return; }
        bool old = !HomePlain && homeMap == null || HomePlain;
        GUI.BeginGroup(map);
        var at = new Rect(homeDrag.x, homeDrag.y, map.width, map.height);
        if (old) GUI.DrawTexture(at, planetMap);
        else GUI.DrawTextureWithTexCoords(at, homeMap, homeMap.width == homeMap.height ? new Rect(0f, 0.25f, 1f, 0.5f) : new Rect(0f, 0f, 1f, 1f));
        if (gameStart == StartHere && HereSet && Event.current.type == EventType.Repaint)
        {
            HomeEdges(out double left, out double low, out double wide);
            double across = (hereChosen.x + 0.5) * WalkCell / UnitsPerView - left, up = ((hereChosen.y + 0.5) * WalkCell / UnitsPerView - low) / (0.5 * wide);
            across = (across - PlanetPeriod * System.Math.Floor(across / PlanetPeriod)) / wide;
            if (across <= 1.0 && up >= 0.0 && up <= 1.0)
            {
                var spot = new Vector2((float)across * map.width, (1f - (float)up) * map.height) + homeDrag;
                Outline(new Rect(spot.x - 6f, spot.y - 6f, 12f, 12f), new Color(0f, 0f, 0f, 0.8f));
                Outline(new Rect(spot.x - 5f, spot.y - 5f, 10f, 10f), GameGold);
            }
        }
        GUI.EndGroup();
        Outline(map, GameLine);
        if (!HomeReady && worldStep == 0)
        {
            Tell(new Rect(map.x, map.y + 6f, map.width, 18f), "Dibujando el mapa…", gameSmall, Color.white);
            if (Event.current.type == EventType.Repaint) homeTold = true;
        }

        // Closer and farther, in its corner, with how much is seen.
        const float key = 34f;
        Rect more = new Rect(map.xMax - key - 5f, map.yMax - key - 5f, key, key), less = new Rect(more.x - key - 5f, more.y, key, key);
        bool enabled = GUI.enabled;
        GUI.enabled = enabled && free && HomeReady;
        if (homeZoom < (homeLayer >= LayerPlates ? 2 : HomeScales.Length - 1) && ZoomKey(more, "+")) HomeZoomTo(homeZoom + 1);
        if (homeZoom > 0 && ZoomKey(less, "−")) HomeZoomTo(homeZoom - 1);
        GUI.enabled = enabled;
        if (homeZoom > 0)
        {
            var says = new Rect(map.x + 5f, map.yMax - 23f, 108f, 18f);
            DrawRect(says, new Color(GameInk.r, GameInk.g, GameInk.b, 0.7f));
            Tell(new Rect(says.x + 5f, says.y, says.width - 6f, says.height), $"{HomeWides[homeZoom]} km de ancho", worldSmall, Color.white);
        }

        Event e = Event.current;
        if (!free || !HomeReady) { homeDown = false; homeDrag = Vector2.zero; return; }
        if (e.type == EventType.MouseDown && map.Contains(e.mousePosition)) { homeDown = true; homeFrom = e.mousePosition; homeDrag = Vector2.zero; e.Use(); }
        else if (e.type == EventType.MouseDrag && homeDown)
        {
            Vector2 gone = e.mousePosition - homeFrom;
            if (homeZoom > 0 && (homeDrag != Vector2.zero || gone.sqrMagnitude > 64f)) homeDrag = gone;
            e.Use();
        }
        else if (e.rawType == EventType.MouseUp && homeDown)
        {
            homeDown = false;
            if (homeDrag != Vector2.zero)
            {
                HomeCentre(homeX - homeDrag.x / map.width * homeWide, homeY + homeDrag.y / map.height * 0.5 * homeWide);
                homeDrag = Vector2.zero;
            }
            else if (map.Contains(e.mousePosition) && (e.mousePosition - homeFrom).sqrMagnitude < 400f) // a place chosen by a tap
            {
                HomePoint(map, e.mousePosition, out double vx, out double vy);
                double span = (double)WalkTilesAround * WalkN, cx = vx * UnitsPerView / WalkCell;
                ChooseHere((long)System.Math.Floor(cx - span * System.Math.Floor(cx / span + 0.5)), (long)System.Math.Floor(vy * UnitsPerView / WalkCell));
                gameSays = "";
            }
            e.Use();
        }

        bool ZoomKey(Rect r, string sign)
        {
            DrawRect(r, new Color(GameInk.r, GameInk.g, GameInk.b, 0.7f));
            return GameButton(r, sign, false);
        }
    }

    // Closer: round the place chosen, if there is one, or on with the middle there was.
    void HomeZoomTo(int zoom)
    {
        if (zoom > homeZoom && gameStart == StartHere && HereSet) { homeX = (hereChosen.x + 0.5) * WalkCell / UnitsPerView; homeY = (hereChosen.y + 0.5) * WalkCell / UnitsPerView; }
        else if (homeZoom == 0) { homeX = planetMapLeft + 0.5 * PlanetScale; homeY = LatitudeSpan; }
        homeZoom = zoom;
        HomeCentre(homeX, homeY);
    }

    void HomeCentre(double x, double y)
    {
        double half = 0.25 * HomeScales[homeZoom]; // of the height that is seen: no farther than the poles
        homeX = x - PlanetPeriod * System.Math.Floor(x / PlanetPeriod + 0.5);
        homeY = System.Math.Min(System.Math.Max(y, half), 2.0 * LatitudeSpan - half);
    }

    // Beside the tab of the world, while it is open.
    void DrawHomeLayers(Rect map)
    {
        const float gap = 3f, tab = 96f;
        float each = (map.width - tab - gap * (HomeLayers.Length - 1)) / HomeLayers.Length;
        for (int l = 0; l < HomeLayers.Length; l++)
        {
            var at = new Rect(map.x + tab + l * (each + gap), map.yMax - 1f, each, 28f);
            if (GameButton(at, "", l == homeLayer)) { homeLayer = l; worldTold = -2 - l; if (l >= LayerPlates && homeZoom > 2) HomeZoomTo(2); } // closer, a plate or a current is one flat colour
            Tell(at, HomeLayers[l], worldSmallMiddle, l == homeLayer ? GameGold : new Color(1f, 1f, 1f, 0.8f));
        }
    }
}
