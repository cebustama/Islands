using UnityEngine;

// PL-14: sitting down and letting the hours go by. Asked for by Claudio on 2026-12-24, after playing 0.14.31. Design:
// Documentation~/research/2026-12-24-story-hands-and-rest.md.
//
// - Sitting is how one is, not what one does: the time goes as before (Esperar, or the hours). Strength comes back twice as fast, by a fire three times,
//   and one gets sleepy as much more slowly. One shows as little as crouching. The first step gets one up.
// - The hours: one sits and the world goes on, some minutes at a time, until then. The cold and the heat end it; an animal that passes by does not.
public partial class NoiseLab
{
    const double SitGains = 2.0, FireGains = 3.0; // times the strength that comes back (ours, larger than life on purpose)
    const double WaitTick = 300.0;                // seconds of the world in each tick, when it is for hours
    const byte TillHours = 0, TillSunrise = 1, TillSunset = 2;

    bool sitting;
    double waitLeft;                              // seconds of the world; 0 = not waiting
    byte waitTill;

    double RestGain => !sitting ? 1.0 : FireNear(3) != null ? FireGains : SitGains;

    void Sit(bool on)
    {
        if (on == sitting || on && BodyStops && !body.spent) return;
        int k = WalkWindowReady ? WalkerCell : -1;
        if (on && (k < 0 || walkMode[k] != StepRule.Walk)) { walkNote = noticeSaid = "nowhere dry to sit"; noticeAt = Time.unscaledTime; return; }
        sitting = on;
        DropGoal("sitting");
        if (on) { walkNote = noticeSaid = FireNear(3) != null ? "you sit by the fire" : "you sit down"; noticeAt = Time.unscaledTime; }
        TraceSay(on ? "sits" : "stands", WalkerCell);
        stillSince = Time.unscaledTime;
        bigDirty = true;
    }

    void WaitFor(double hours, byte till)
    {
        SetIdle(false, "the hours");
        DropGoal("the hours");
        if (!sitting) Sit(true);
        if (!sitting) return;
        Rest(0, "the hours");
        Rest(1, till == TillSunrise ? "till sunrise" : till == TillSunset ? "till sunset" : "for hours");
        waitLeft = 3600.0 * hours;
        waitTill = till;
        walkNote = "";
    }

    // From BodyStep, once a tick has gone by. up: the sun was, before it.
    void WaitGoesBy(double world, bool up)
    {
        if (waitLeft <= 0.0 || restMode != 1) return;
        waitLeft -= world;
        bool now = SunHere.z >= 0.0;
        string why = waitTill == TillSunrise && now && !up ? "you waited till sunrise" : waitTill == TillSunset && !now && up ? "you waited till sunset" : waitLeft <= 0.0 ? "the wait is over" : null;
        if (why == null) return;
        Rest(0, why);
        walkNote = noticeSaid = why;
        noticeAt = Time.unscaledTime;
    }

    string WaitSays()
    {
        if (restMode == 2) return $"{HourText(walkHour)} · Duermes. Toca Parar para despertar.";
        if (restMode != 1 || waitLeft <= 0.0) return null;
        int minutes = (int)System.Math.Ceiling(waitLeft / 60.0);
        return $"{HourText(walkHour)} · " + (waitTill == TillSunrise ? "Esperas el amanecer." : waitTill == TillSunset ? "Esperas el anochecer." : $"Esperas: quedan {minutes / 60} h {minutes % 60} min.") +
            (FireNear(3) is Campfire f && f.Lasts < (waitTill == TillSunrise ? HoursToSunrise() * 3600.0 : waitTill == TillSunset ? 0.0 : waitLeft) ? $" El fuego solo aguanta {Hours(f.Lasts)}." : "") + " Toca Parar para dejarlo.";
    }

    void DrawRestPanel(Rect r, bool alive)
    {
        const float high = 38f, gap = 6f;
        string fire = FireLastsEs();
        PanelBox(r, 3f * (high + gap) + 2f * 34f + 12f + (fire == null ? 0f : 34f), sitting ? "Estás sentado" : "Descansar", out Rect box, out float x, out float y, out float wide);
        float third = (wide - 2f * gap) / 3f, half = (wide - gap) / 2f;
        if (GameButton(new Rect(x, y, half, high), sitting ? "Levantarse" : "Sentarse", sitting, alive, false, true)) { ClosePanel(); Sit(!sitting); }
        if (GameButton(new Rect(x + half + gap, y, half, high), "Dormir", false, alive && body.awake > 1.0, false, true)) { ClosePanel(); Sit(true); Rest(2, "by hand"); }
        y += high + 2f;
        Tell(new Rect(x, y, wide, 32f), "Sentado recuperas fuerzas el doble de rápido, y el triple junto al fuego. Además, se te ve menos.", gameSays2, new Color(1f, 1f, 1f, 0.6f));
        y += 34f;
        if (fire != null) { Tell(new Rect(x, y, wide, 32f), fire, gameSays2, GameGold); y += 34f; }
        Tell(new Rect(x, y, wide, 18f), "Esperar sentado", gameSays2, Color.white);
        y += 18f;
        int[] hours = { 1, 3, 6 };
        for (int h = 0; h < 3; h++) if (GameButton(new Rect(x + h * (third + gap), y, third, high), $"{hours[h]} h", false, alive, false, true)) { ClosePanel(); WaitFor(hours[h], TillHours); }
        y += high + gap;
        bool up = SunHere.z >= 0.0;
        if (GameButton(new Rect(x, y, half, high), "Al amanecer", false, alive && !up, false, true)) { ClosePanel(); WaitFor(24.0, TillSunrise); }
        if (GameButton(new Rect(x + half + gap, y, half, high), "Al anochecer", false, alive && up, false, true)) { ClosePanel(); WaitFor(24.0, TillSunset); }
        y += high + 2f;
        Tell(new Rect(x, y, wide, 32f), "Se interrumpe si el frío o el calor empiezan a hacerte daño.", gameSays2, new Color(1f, 1f, 1f, 0.6f));
        PanelEnds(r, box);
    }
}
