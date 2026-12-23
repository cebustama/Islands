using System.Collections.Generic;
using UnityEngine;

// PL-14: the panel in sections that fold, and what stops Idle. Asked for by Claudio on 2026-12-23.
// Design: Documentation~/planning/active/ARRANQUE_tiempo_y_panel.md.
//
// - Section: a line with a name; a tap folds or opens what is under it. This device remembers which are open.
// - What is folded is not drawn, and a slider that is not drawn cannot play. So while a battery asks for one (playAsk) every section is
//   drawn, and the one that has it stays until its play ends. The user's own folding is not touched.
// - What is drawn is decided on Layout and kept until the next one: the same controls from Layout to Repaint.
// - The stops of Idle: each on or off, some with a limit. One is given when the limit is passed, not for as long as it is.
//   Being spent, unconscious or at the end of an adventure always stops: there is nothing one can do then.
public partial class NoiseLab
{
    const string SectionsKey = "NoiseLab.sections", StopsKey = "NoiseLab.stops";
    const string SectionsOpen = "adventure;foot;time", StopsOpen = "cold=36.5;heat=37.5;current=2;noticed"; // as the app opens

    HashSet<string> sectionsOpen;
    readonly HashSet<string> sectionsDrawn = new HashSet<string>();
    string sectionPlays;              // the one with the slider that a battery is playing
    string sectionNow;
    bool sectionAsked;                // on this Layout a battery was asking when the section began
    GUIStyle sectionStyle;

    // The line of a section. True = draw what is in it.
    bool Section(string key, string name, string says)
    {
        SectionEnds();
        if (sectionsOpen == null) sectionsOpen = new HashSet<string>(PlayerPrefs.GetString(SectionsKey, SectionsOpen).Split(';'));
        if (sectionStyle == null) sectionStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        if (Event.current.type == EventType.Layout)
        {
            if (playing == null) sectionPlays = null;
            if (sectionsOpen.Contains(key) || playAsk != null || sectionPlays == key) sectionsDrawn.Add(key); else sectionsDrawn.Remove(key);
            sectionAsked = playAsk != null;
        }
        bool drawn = sectionsDrawn.Contains(key), before = GUI.changed;
        GUILayout.Space(4f);
        if (GUILayout.Button(new GUIContent((sectionsOpen.Contains(key) ? "−  " : "+  ") + name, says), sectionStyle, GUILayout.Height(32f), GUILayout.ExpandWidth(true)))
        {
            if (!sectionsOpen.Remove(key)) sectionsOpen.Add(key);
            PlayerPrefs.SetString(SectionsKey, string.Join(";", sectionsOpen));
            PlayerPrefs.Save();
        }
        if (Event.current.type == EventType.Repaint)
        {
            Rect r = GUILayoutUtility.GetLastRect();
            DrawRect(new Rect(r.x, r.y, r.width, 1f), new Color(1f, 1f, 1f, 0.18f));
        }
        GUI.changed = before; // folding changes nothing of the map
        sectionNow = key;
        return drawn;
    }

    // Also after the last: did the battery find its slider in the section that ends?
    void SectionEnds()
    {
        if (sectionNow != null && Event.current.type == EventType.Layout && sectionAsked && playAsk == null && playing != null) sectionPlays = sectionNow;
        sectionNow = null;
    }

    // ---------------------------------------------------------------------------------
    // What stops Idle
    // ---------------------------------------------------------------------------------

    bool stopCold, stopHeat, stopRested, stopCurrent, stopSun, stopTide, stopNoticed;
    float stopColdAt, stopHeatAt, stopCurrentAt;
    bool stopsRead;
    string idleWhy = "";              // the last one, beside the button
    long idleX, idleY;                // the cell of the last tick, and whether it was in water
    bool idleWet, idleHere;

    // "cold=36.5;sun": those named are on, the others off. Null = as this device keeps them.
    void ReadStops(string text)
    {
        stopsRead = true;
        if (text == null) text = PlayerPrefs.GetString(StopsKey, StopsOpen);
        stopCold = stopHeat = stopRested = stopCurrent = stopSun = stopTide = stopNoticed = false;
        stopColdAt = 36.5f; stopHeatAt = 37.5f; stopCurrentAt = 2f;
        foreach (string part in text.Split(';'))
        {
            string[] by = part.Split('=');
            bool has = by.Length > 1 & TryF(by.Length > 1 ? by[1].Trim() : "", out float at);
            switch (by[0].Trim())
            {
                case "cold": stopCold = true; if (has) stopColdAt = Mathf.Clamp(at, 28f, 36.9f); break;
                case "heat": stopHeat = true; if (has) stopHeatAt = Mathf.Clamp(at, 37.1f, 42f); break;
                case "rested": stopRested = true; break;
                case "current": stopCurrent = true; if (has) stopCurrentAt = Mathf.Clamp(at, 0.2f, 5f); break;
                case "sun": stopSun = true; break;
                case "tide": stopTide = true; break;
                case "noticed": stopNoticed = true; break;
            }
        }
    }

    string StopsText()
    {
        var on = new List<string>();
        if (stopCold) on.Add("cold=" + F(stopColdAt));
        if (stopHeat) on.Add("heat=" + F(stopHeatAt));
        if (stopRested) on.Add("rested");
        if (stopCurrent) on.Add("current=" + F(stopCurrentAt));
        if (stopSun) on.Add("sun");
        if (stopTide) on.Add("tide");
        if (stopNoticed) on.Add("noticed");
        return string.Join(";", on);
    }

    void StopsControls()
    {
        if (!stopsRead) ReadStops(null);
        bool before = GUI.changed;
        GUI.changed = false;
        GUILayout.Label(new GUIContent("Idle stops for", "What brings Idle back to By turns, each on or off. Having no strength left, fainting and the end of an adventure always do."));
        GUILayout.BeginHorizontal();
        stopCold = HeightButton(stopCold, "Cold", "The body gets colder than this; and again at 35, 32 and 29 °C.");
        stopHeat = HeightButton(stopHeat, "Heat", "The body gets hotter than this; and again at 38.5, 40 and 41.5 °C.");
        stopRested = HeightButton(stopRested, "Rested", "Your strength is back, as far as it goes: to get your breath back and go on.");
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        stopCurrent = HeightButton(stopCurrent, "Current", "Afloat, the river takes you into water faster than this: a rapid is near.");
        stopSun = HeightButton(stopSun, "Sun", "The sun rises or sets. The hour only moves with Time over 0.");
        stopTide = HeightButton(stopTide, "Tide", "The water reaches the cell you stand on, or leaves it. The tide only moves with Time over 0.");
        stopNoticed = HeightButton(stopNoticed, "Noticed", "You see or hear an animal, or one gives a sign that it has noticed you. Each kind of news, once in 30 s.");
        GUILayout.EndHorizontal();
        if (stopCold) stopColdAt = Mathf.Round(10f * Slider("Stop cold", stopColdAt, 28f, 36.9f, "0.0", "°C of the body under which Idle stops. 36.5 = half a degree lost; at 35 one is in danger.", 0.1f)) / 10f;
        if (stopHeat) stopHeatAt = Mathf.Round(10f * Slider("Stop heat", stopHeatAt, 37.1f, 42f, "0.0", "°C of the body over which Idle stops. 37.5 = half a degree more; at 40 one is in danger.", 0.1f)) / 10f;
        if (stopCurrent) stopCurrentAt = Mathf.Round(10f * Slider("Stop current", stopCurrentAt, 0.2f, 5f, "0.0", "m/s of the water that carries you over which Idle stops. One swims at 0.4; a rapid runs at 3 to 5.", 0.1f)) / 10f;
        if (GUI.changed && battery == null) PlayerPrefs.SetString(StopsKey, StopsText());
        GUI.changed = before; // nothing of the picture reads them
    }

    // The limit passed between two ticks, or null. A limit further on is given too: the body goes on cooling.
    string BodyStop(double before, double now)
    {
        if (stopCold)
        {
            if (before >= stopColdAt && now < stopColdAt) return $"your body is under {stopColdAt:0.0} °C";
            foreach (double mark in ColdMarks) if (mark < stopColdAt && before >= mark && now < mark) return $"your body is under {mark:0.0} °C";
        }
        if (stopHeat)
        {
            if (before <= stopHeatAt && now > stopHeatAt) return $"your body is over {stopHeatAt:0.0} °C";
            foreach (double mark in HotMarks) if (mark > stopHeatAt && before <= mark && now > mark) return $"your body is over {mark:0.0} °C";
        }
        return null;
    }

    double CurrentAt(int k) => walkFlowX == null ? 0.0 : walkCurrent * System.Math.Sqrt((double)walkFlowX[k] * walkFlowX[k] + (double)walkFlowY[k] * walkFlowY[k]);

    // The tide: is the cell one stands on wet, when it was not on the last tick, or the other way round? `carried`: one is on another.
    string TideStop(int k, bool carried)
    {
        bool wet = walkMode[k] != StepRule.Walk, same = idleHere && idleX == WalkX && idleY == WalkY, turned = same && wet != idleWet;
        idleX = WalkX;
        idleY = WalkY;
        idleWet = wet;
        idleHere = !carried;
        return stopTide && turned ? wet ? "the water has reached you" : "the water has gone from here" : null;
    }
}
