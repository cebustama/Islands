using UnityEngine;

// PL-14: one animal looked at: what it gets of you now, by each sense. Asked for by Claudio on 2026-12-24: «seleccionar una entidad y analizar en
// ese punto del tiempo sus sentidos, y así saber si te ve o no».
//
// - With Mirar, a tap on a guanaco that is seen says it in words. No time goes by. Its areas are drawn only if one asks for them with «Ver sentidos», and
//   stay after Mirar; until 0.14.30 Mirar drew them by itself (Claudio, 2026-12-24: it did not convince). Out of sight for some seconds, they go.
// - Yellow: the cells where it would see you, going as you go. Blue: from where it would hear you. Orange: from where it would smell you. All by the
//   same rule that decides (SensesOf), so what is drawn is what happens.
// - Not one's own senses, but the rule told aloud: a help one asks for, as the reach of the stone.
public partial class NoiseLab
{
    Animal looked, pinned;     // pinned: its areas stay while one moves, as long as it is seen (Claudio, 2026-12-24)
    const double PinnedLost = 5.0; // seconds of the animals' clock without seeing it
    double pinnedAt;               // when it was last seen
    string pinnedSays = "";
    string lookedSays = "";

    // What an animal gets of one who goes so, standing (dx, dy) metres from it (from who walks to the animal): three reaches, in metres. The look, before
    // what is in between.
    void SensesOf(Animal a, in Foot it, in Foot me, long x, long y, double dx, double dy, byte how, double sky, double calm, out double sees, out double hears, out double smells)
    {
        double steps = SenseRule.Loud(me.type, me.thing) * SenseRule.Sounds(how) * Species.Person.treads, own = SenseRule.Loud(it.type, it.thing) * SenseRule.Sounds(a.gait) * Species.Guanaco.treads;
        sees = SenseRule.Faces(Species.Guanaco.field, a.gait == SenseRule.Still, a.faceX, a.faceY, -dx, -dy) ? SenseRule.Sight(Species.Guanaco, Species.Person, how, SenseRule.Cover(me.type, me.thing, sitting || how == SenseRule.Sneak), LightAt(x, y, sky)) : 0.0;
        hears = SenseRule.Hearing(Species.Guanaco, steps, calm, RiverAt(a.x, a.y), own);
        smells = SenseRule.Smell(Species.Guanaco, dx, dy, windX, windY);
    }

    static double EyeOf(byte how) => how == SenseRule.Sneak ? 0.9 : Species.Person.eye;

    // As one went the last seconds; standing, as one would go.
    byte GoingNow(in Foot me) => GoesAs(ModeOf(me), gaitTold || gaitNow == SenseRule.Still ? gait : gaitNow);

    // False: there is none looked at, or it is not seen any more.
    bool DrawInsight(Color32[] pixels, int wide)
    {
        lookedSays = pinnedSays = "";
        if (pinned != null && animals.Contains(pinned) && Shown(pinned)) pinnedAt = animalClock;
        else if (pinned != null && battery == null && (!animals.Contains(pinned) || animalClock - pinnedAt > PinnedLost)) // it went off, or one lost it
        {
            pinned = null;
            TraceSay("pin", WalkerCell, "is", "lost");
            if (walkNote == "") { walkNote = noticeSaid = "you lost sight of it: its senses go"; noticeAt = Time.unscaledTime; }
        }
        Animal a = looked ?? pinned;
        if (a == null) return false;
        if (!animals.Contains(a) || !Shown(a) && battery == null || !FootAt(a.x, a.y, out Foot it) || !FootAt(WalkX, WalkY, out Foot mine))
        {
            if (looked != null) lookSet = false;
            looked = null; // one pinned waits till it is seen again
            return false;
        }
        if (looked != null) { lookX = a.x; lookY = a.y; }
        bool draws = a == pinned || battery != null;
        byte how = GoingNow(mine);
        double sky = SenseRule.Light(SunHere.z, MoonLight), calm = SenseRule.Calm(System.Math.Sqrt(windX * windX + windY * windY)), itsEye = it.height + Species.Guanaco.eye;
        int n = shownAcross, block = wide / n;
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        var hears = new bool[n * n];
        var smells = new bool[n * n];
        for (int k = 0; draws && k < hears.Length; k++)
        {
            long x = x0 + k % n, y = y0 + k / n;
            if (!FootAt(x, y, out Foot me)) continue;
            double dx = EastOf(x, a.x) * WalkMetres, dy = (a.y - y) * WalkMetres, far = System.Math.Max(WalkMetres, System.Math.Sqrt(dx * dx + dy * dy));
            SensesOf(a, it, me, x, y, dx, dy, how, sky, calm, out double see, out double hear, out double smell);
            hears[k] = hear > far;
            smells[k] = smell > far;
            if (see <= far || ModeOf(me) == StepRule.Blocked || see * LineBetween(x, y, me.height + EyeOf(how), a.x, a.y, itsEye) <= far) continue;
            for (int r = 0; r < block; r++)
                for (int b = 0, p = (k / n * block + r) * wide + k % n * block; b < block; b++, p++) pixels[p] = Color32.Lerp(pixels[p], SeeYellow, 0.3f);
        }
        int wi = (int)(WalkX - closeX / WalkCell) - shownI, wj = (int)(WalkY - closeY / WalkCell) - shownJ;
        if (draws) Border(pixels, wide, HearBlue, 0.9f, (dx, dy, k) => hears[(wj + dy) * n + wi + dx]);
        if (draws) Border(pixels, wide, SmellOrange, 0.9f, (dx, dy, k) => smells[(wj + dy) * n + wi + dx]);

        double mx = EastOf(WalkX, a.x) * WalkMetres, my = (a.y - WalkY) * WalkMetres, metres = System.Math.Max(WalkMetres, System.Math.Sqrt(mx * mx + my * my));
        SensesOf(a, it, mine, WalkX, WalkY, mx, my, how, sky, calm, out double sees, out double heard, out double smelt);
        double line = LineBetween(WalkX, WalkY, mine.height + EyeOf(how), a.x, a.y, itsEye);
        string One(bool yes, string does) => (yes ? "" : "no ") + does;
        if (a == pinned) pinnedSays = $"Guanaco a {metres:0} m: {One(sees * line > metres, "te ve")}, {One(heard > metres, "te oye")}, {One(smelt > metres, "te huele")}.";
        string Reach(double reach) => reach > metres ? "sí" : $"no, a menos de {System.Math.Max(1.0, System.Math.Floor(reach)):0} m";
        string look = sees <= 0.0 ? "no, mira a otro lado" : sees > metres && sees * line <= metres ? "no, algo te tapa" : Reach(sees * System.Math.Max(line, 0.05));
        string knows = a.does == Stunned ? "está aturdido" : a.ofYou.sure >= SenseRule.Sure ? "sabe de ti" + (a.ofYou.by == SenseRule.Told ? ": lo avisaron" : WithEs(a.ofYou.with) is string by && by != "" ? $": {by}" : "") : a.ofYou.sure >= SenseRule.Hint ? $"sospecha ({a.ofYou.sure:0} de 75)" : "no sabe de ti";
        lookedSays = $"Guanaco a {metres:0} m, {DoesEs[a.does]}; {knows}. {(how == SenseRule.Sneak ? "En sigilo" : how == SenseRule.Run ? "Corriendo" : "Andando")}: ¿te ve? {Capital(look)}. ¿Te oye? {Capital(Reach(heard))}. ¿Te huele? {Capital(Reach(smelt))}.";
        return draws;
    }

    // What it has known one by: «te vio y te oyó».
    static string WithEs(byte with)
    {
        string says = "";
        void And(string one) => says = says == "" ? one : says.Contains(" y ") ? says.Replace(" y ", ", ") + " y " + one : says + " y " + one;
        if ((with & 1) != 0) And("te vio");
        if ((with & 2) != 0) And("te oyó");
        if ((with & 4) != 0) And("te olió");
        return says;
    }
}
