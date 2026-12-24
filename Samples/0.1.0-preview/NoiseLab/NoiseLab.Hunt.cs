using System.Collections.Generic;
using UnityEngine;

// PL-14: the torch, the stone and the hunt. Asked for by Claudio on 2026-12-23. Design: Documentation~/research/2026-12-23-senses-view-and-guanaco.md, 6.
//
// - The stone has no dice within 10 m: it hits an animal that does not know of one, or from under 6 m; never one that runs, nor through a trunk.
//   From 10 to 20 m (Claudio, 2026-12-24) it may miss one that does not know of one: 70 % to 30 %, told before throwing. Three to each game. Where it falls it sounds, and who did not know of one looks there.
// - The hunt is an adventure whose goal is a herd: to hit a guanaco and to touch it. Touching it ends it, hit or not.
// - The torch only lights: 12 m, for one's eyes and for theirs.
// - The hunter of the batteries is a program: it goes round to have the wind in its face, sneaks, throws and runs. It says whether a hunt can
//   be done, not whether it is fun.
public partial class NoiseLab
{
    const int StonesEach = 3;
    const double StoneFar = 20.0, StoneReach = 10.0, StoneSure = 6.0; // metres; from under so many also one that knows. How long it stuns for: KeenStuns (NoiseLab.Animals)
    const double StoneLoud = 1000.0;                                 // at a metre: 60 dB

    bool torchOn, throwing;      // the next tap throws
    bool hunting, huntPlaced, huntHit;
    int huntsDone;               // herds touched with the same body
    int hunterSteps;             // of a battery: those its program may still take
    bool hunterCreeps;           // it goes on sneaking after a hit, as Claudio did
    string hunterSaid = "";

    static double StoneChance(double metres) => Items[Stone].Chance(metres);

    // Of hitting this one now, with nothing in between.
    double Odds(in Item it, Animal a)
    {
        double far = MetresTo(a.x, a.y);
        return a.gait == SenseRule.Run || a.ofYou.sure >= SenseRule.Sure && far >= it.sure ? 0.0 : it.Chance(far);
    }

    // At a cell of the world: the animal seen there, or one or two cells away, as a finger is no finer.
    // What one holds (NoiseLab.Items). By hand, at one it cannot hit: the first tap only says so.
    void Throw(long x, long y)
    {
        Item what = Items[held];
        bool byHand = throwing;
        throwing = false;
        if (!WalkWindowReady || bigDirty || BodyStops) return;
        Animal at = null;
        double nearest = 0.6 + FingerCells; // NoiseLab.Near
        foreach (Animal a in animals)
        {
            if (!Shown(a) && battery == null) continue;
            double dx = EastOf(x, a.x), dy = a.y - y, off = System.Math.Sqrt(dx * dx + dy * dy);
            if (off < nearest) { nearest = off; at = a; }
        }
        if (at != null) { x = at.x; y = at.y; }
        bigDirty = true; // its reach goes from the picture
        double far = MetresTo(x, y);
        if (has[held] <= 0) { walkNote = held == Stone ? "no stones left" : "nothing to throw"; return; }
        if (far > what.far) { walkNote = $"too far for {(held == Muck ? "" : "a ")}{what.name}: {what.far:0} m at most"; throwing = byHand; return; }
        if (x == WalkX && y == WalkY) return;
        FootAt(WalkX, WalkY, out Foot me);
        bool shut = !FootAt(x, y, out Foot it) || LineBetween(WalkX, WalkY, me.height + Species.Person.eye, x, y, it.height + 1.0) < 0.05;
        bool runs = at != null && at.gait == SenseRule.Run, ready = at != null && at.ofYou.sure >= SenseRule.Sure && far >= what.sure, could = at != null && !shut && !runs && !ready;
        if (byHand && battery == null && at != null && !could && warnedOf != (at.id, walkSteps, held))
        {
            warnedOf = (at.id, walkSteps, held);
            throwing = true;
            walkNote = shut ? "it would miss: something in between" : runs ? "it would miss: it runs" : "it would miss: it knows of you";
            return;
        }
        has[held]--;
        bool hits = could && (far <= what.reach || AdventureRule.Draw(seed ^ adventureNo * 7919, walkSteps * 4 + has[held] + 7919 * held, AnimalUse - 3) % 1000u < 1000.0 * what.Chance(far)), wide = could && !hits;
        faceX = System.Math.Sign(EastOf(WalkX, x));
        faceY = System.Math.Sign(y - WalkY);
        if (hits && what.stuns <= 0.0) // it does not hurt: it runs
        {
            at.ofYou.sure = 100.0;
            at.ofYou.x = WalkX;
            at.ofYou.y = WalkY;
        }
        else if (hits)
        {
            at.stunned = what.stuns * KeenStuns[animalKeen] + 1.0; // the throw itself takes one
            at.does = Stunned;
            at.gait = SenseRule.Still;
            huntHit = true;
        }
        if (TraceBegin("stone", WalkerCell)) { TraceAdd("is", what.name); TraceAdd("metres", far); TraceAdd("animal", at?.id ?? 0); TraceAdd("result", hits ? "hit" : at == null ? "ground" : shut ? "something between" : runs ? "it runs" : wide ? "wide" : "it saw it coming"); TraceAdd("chance", at == null ? 0.0 : what.Chance(far)); TraceAdd("left", has[held]); TraceEnd(); }
        double calm = SenseRule.Calm(System.Math.Sqrt(windX * windX + windY * windY));
        foreach (Animal a in animals)
        {
            if (a.stunned > 0.0 || !OnGround(a.x, a.y) || a.ofYou.sure >= SenseRule.Sure) continue;
            double dx = EastOf(x, a.x), dy = a.y - y, off = System.Math.Max(WalkMetres, WalkMetres * System.Math.Sqrt(dx * dx + dy * dy));
            if (SenseRule.Hearing(Species.Guanaco, what.loud, calm, RiverAt(a.x, a.y), 0.0) <= off) continue;
            a.ofYou.sure = System.Math.Max(a.ofYou.sure, 50.0);
            a.ofYou.x = x;
            a.ofYou.y = y;
            a.ofYou.doubt = 1.0;
            a.ofYou.by = SenseRule.Hears;
        }
        Fly1(held, x, y, Falls(held, x, y));
        Rest(0, "a stone");
        SpendTime(WalkerCell, 1.0, BodyRule.Still + 1.0);
        stillSince = Time.unscaledTime;
        senseNote = "";
        noticeSaid = "";
        walkNote = hits ? what.stuns <= 0.0 ? "you hit it, and it runs" : $"{HitNote}{(what.stuns * KeenStuns[animalKeen]).ToString("0.#", Inv)} s" : at == null ? $"the {what.name} falls{(fellWet ? " in the water" : "")}" : shut ? "you missed: there is something in between" : runs ? "you missed: it was running" : wide ? "you missed: from so far it is not sure" : "you missed: it saw it coming";
        AdventureCheck(WalkerCell);
        viewStale = bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; }
    }

    const string HitNote = "you hit it: run, it wakes in ";

    // Beside one that has not been touched yet.
    Animal TouchHere()
    {
        foreach (Animal a in animals) if (!a.touched && System.Math.Abs(a.y - WalkY) <= 1 && System.Math.Abs(EastOf(WalkX, a.x)) <= 1) return a;
        return null;
    }

    bool HuntOver()
    {
        if (!hunting || !adventure || !animalsOn || TouchHere() == null) return false;
        return true;
    }

    // On from one touched, with the same body: it runs, and there is another herd.
    void HuntOn()
    {
        foreach (Animal a in animals)
        {
            if (System.Math.Abs(a.y - WalkY) > 1 || System.Math.Abs(EastOf(WalkX, a.x)) > 1) continue;
            a.touched = true;
            a.stunned = 0.0;
            a.ofYou.sure = 100.0;
            a.ofYou.x = WalkX;
            a.ofYou.y = WalkY;
            a.warned = true;
        }
        huntsDone++;
        huntPlaced = huntHit = false;
        viewStale = bigDirty = true;
    }

    // ---- The hunter of a battery: a step, or a stone

    void HunterStep()
    {
        hunterSteps--;
        Animal a = Nearest(b => !b.touched);
        if (a == null || AdventureOver) { hunterSteps = 0; hunterSaid = a == null ? "nothing to hunt" : ""; return; }
        double far = MetresTo(a.x, a.y);
        bool knows = a.ofYou.sure >= SenseRule.Sure;
        FootAt(WalkX, WalkY, out Foot me);
        FootAt(a.x, a.y, out Foot it);
        if (has[held] == 0) held = Stone;
        if (has[held] > 0 && far <= Items[held].reach && a.stunned <= 0.0 && a.gait != SenseRule.Run && (!knows || far < Items[held].sure) && LineBetween(WalkX, WalkY, me.height + Species.Person.eye, a.x, a.y, it.height + 1.0) >= 0.05) { Throw(a.x, a.y); return; }
        gait = a.stunned > 0.0 && !hunterCreeps ? SenseRule.Run : SenseRule.Sneak;
        walkToX = a.x;
        walkToY = a.y;
        double u = System.Math.Sqrt(windX * windX + windY * windY);
        if (a.stunned <= 0.0 && u >= 0.5 && far > 13.0)
        {
            double along = (EastOf(a.x, WalkX) * windX + (WalkY - a.y) * windY) / u; // cells down the wind of the animal: where its smell comes to one
            if (along < 6.0) { walkToX += (long)System.Math.Round(14.0 * windX / u); walkToY += (long)System.Math.Round(14.0 * windY / u); }
        }
        if (!WalkPlan(out int sx, out int sy) || !WalkOneStep(sx, sy))
        {
            walkPath.Clear();
            IdleTick(WalkerCell, SenseRule.Tick * 2.0);
        }
    }

    // ---- Run all tests: the view by Burst and in plain C#; a line and the same one back; a herd that lives the same twice; what the rule says.
    string SenseCheck()
    {
        if (!RiversAvailable) return "";
        bool hadPicture = bigPicture != null, keepWalking = walking, keepAnimals = animalsOn, keepHunting = hunting, keepSenses = sensesOn;
        BigColour keepColour = bigColour;
        float keepWanted = bigWanted, keepScale = bigScale, keepHour = walkHour, keepDay = yearDay, keepMoon = moonDay, keepTime = walkTime;
        long keepX = ViewX, keepY = ViewY;
        byte keepGait = gait;
        int keepKeen = animalKeen;
        double keepClock = clockHour, keepDrift = driftClock, keepWorld = walkWorld;
        Body keepBody = body;
        try
        {
            bigColour = BigColour.Ground;
            walking = animalsOn = sensesOn = true;
            hunting = true;
            walkTime = 0f;
            walkHour = 12f;
            string Live(out string end)
            {
                ClearAnimals();
                walkWorld = 0.0;
                MakeBigPicture(WalkScale);
                for (int c = 0; c < animals.Count && c < 8; c++) // near enough to hear one run
                    if (FootAt(WalkX + 12, WalkY + c - 4, out Foot near) && ModeOf(near) == StepRule.Walk && AnimalAt(WalkX + 12, WalkY + c - 4) == null) { animals[c].x = WalkX + 12; animals[c].y = WalkY + c - 4; }
                int calls = 0, runs = 0, known = 0;
                var ms = new List<float>();
                for (int s = 0; s < 120; s++)
                {
                    AnimalsGoBy(1.0, s < 60 ? SenseRule.Still : SenseRule.Run, false);
                    ms.Add(animalMs);
                    foreach (Animal a in animals) { if (a.does == Warning) calls++; if (a.does == Fleeing) runs++; if (a.ofYou.sure >= SenseRule.Sure) known++; }
                }
                ms.Sort();
                var says = new System.Text.StringBuilder();
                foreach (Animal a in animals) says.Append($"{a.x},{a.y},{a.does},{a.ofYou.sure:R},{a.yours.sure:R},{a.ofYou.with},{a.drinksAt:R};");
                var left = new List<long>(signs.Keys); // NoiseLab.Tracks
                left.Sort();
                foreach (long key in left) { Sign s = signs[key]; says.Append($"{key},{s.kind},{s.dx},{s.dy},{s.when:R},{s.herd},{s.found};"); }
                end = says.ToString();
                return $"{animals.Count} animals, two minutes, the second one running on the spot: {known} seconds of one that knows, {calls} calling, {runs} running; {ms[ms.Count / 2]:0.00} ms for each second (median), {ms[ms.Count - 1]:0.00} the slowest; {SignSummary()}";
            }
            string keen = "";
            foreach (int how in new[] { 0, 2 }) { animalKeen = how; keen += $"\nsenses, {HardNames[how]}: {Live(out _)}"; }
            animalKeen = 1;
            string lived = Live(out string once);
            Live(out string twice);
            byte[] plain = ViewFrom(false), fast = null;
            var by = new float[9];
            for (int s = 0; s < by.Length; s++)
            {
                var watch = System.Diagnostics.Stopwatch.StartNew();
                fast = ViewFrom(true);
                by[s] = (float)watch.Elapsed.TotalMilliseconds;
            }
            System.Array.Sort(by);
            int differ = 0, seen = 0, oneWay = 0, pairs = 0;
            for (int k = 0; k < plain.Length; k++) { if (plain[k] != fast[k]) differ++; seen += fast[k]; }
            long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
            for (int p = 0; p < 2000; p++)
            {
                uint d = AdventureRule.Draw(seed, p, AnimalUse - 2);
                long ax = x0 + d % 64u % walkAcross, ay = y0 + (d >> 6) % 64u % walkAcross, bx = x0 + (d >> 12) % 64u % walkAcross, by2 = y0 + (d >> 18) % 64u % walkAcross;
                FootAt(ax, ay, out Foot f);
                FootAt(bx, by2, out Foot g);
                pairs++;
                if (LineBetween(ax, ay, f.height + 1.6, bx, by2, g.height + 0.9) != LineBetween(bx, by2, g.height + 0.9, ax, ay, f.height + 1.6)) oneWay++;
            }
            string Heard(byte type, byte thing, double river) => $"{SenseRule.Hearing(Species.Guanaco, SenseRule.Loud(type, thing), SenseRule.Calm(3.0), river, 0.0):0}";
            string Odds(double metres) { int hit = 0; for (int n = 0; n < 2000; n++) if (AdventureRule.Draw(seed ^ 7919, n * 4 + 3, AnimalUse - 3) % 1000u < 1000.0 * StoneChance(metres)) hit++; return $"{metres:0} m {100.0 * StoneChance(metres):0} % ({hit / 20.0:0.0} % of 2000 draws)"; }
            double quiet = SenseRule.RiverLoud / 4.0; // two metres from a river of 1 m/s
            return ItemCheck() + $"\nsenses: the view from here: plain C# against Burst {differ} of {plain.Length} cells differ, {seen} seen, {by[4]:0.00} ms (median of 9, with its copies); of {pairs} lines, {oneWay} are not the same back; the same two minutes lived twice {(once == twice ? "are the same" : "DIFFER")}: {lived}{keen}" +
                   $"\nsenses, metres from which a guanaco hears a person walking, wind of 3 m/s (and two metres from a river): grass {Heard(CellJob.Grass, 0, 0)} ({Heard(CellJob.Grass, 0, quiet)}), scrub {Heard(CellJob.Scrub, CoverRule.Shrub, 0)} ({Heard(CellJob.Scrub, CoverRule.Shrub, quiet)}), forest {Heard(CellJob.Forest, 0, 0)} ({Heard(CellJob.Forest, 0, quiet)}), bamboo {Heard(CellJob.Forest, CoverRule.Bamboo, 0)} ({Heard(CellJob.Forest, CoverRule.Bamboo, quiet)}); " +
                   $"sees one on grass by day running, walking, sneaking, still: {SenseRule.Sight(Species.Guanaco, Species.Person, SenseRule.Run, 1.0, 1.0):0}, {SenseRule.Sight(Species.Guanaco, Species.Person, SenseRule.Walk, 1.0, 1.0):0}, {SenseRule.Sight(Species.Guanaco, Species.Person, SenseRule.Sneak, 0.75, 1.0):0}, {SenseRule.Sight(Species.Guanaco, Species.Person, SenseRule.Still, 1.0, 1.0):0}, and walking under a full moon {SenseRule.Sight(Species.Guanaco, Species.Person, SenseRule.Walk, 1.0, 0.12):0}; " +
                   $"smells one 30 m up the wind: {(SenseRule.Smell(Species.Guanaco, 30, 0, 3, 0) > 30 ? "yes" : "no")}, down the wind: {(SenseRule.Smell(Species.Guanaco, -30, 0, 3, 0) > 30 ? "yes" : "no")}; a stone at one that does not know: {Odds(9.0)}, {Odds(11.0)}, {Odds(15.0)}, {Odds(20.0)}, {Odds(21.0)}; running on the level {SenseRule.RunEffort(0, 1, 0.536):0.0} METs";
        }
        finally
        {
            walking = keepWalking;
            animalsOn = keepAnimals;
            hunting = keepHunting;
            sensesOn = keepSenses;
            gait = keepGait;
            animalKeen = keepKeen;
            walkTime = keepTime;
            walkHour = keepHour;
            clockHour = keepClock;
            yearDay = keepDay;
            moonDay = keepMoon;
            driftClock = keepDrift;
            walkWorld = keepWorld;
            body = keepBody;
            ClearAnimals();
            walkNote = "";
            bigColour = keepColour;
            SetView(keepX, keepY);
            bigWanted = keepWanted;
            bigScale = keepScale;
            bigHeightsKey = bigClimateKey = null;
            if (!hadPicture && bigPicture != null) { Destroy(bigPicture); bigPicture = null; }
            else if (hadPicture) bigDirty = true;
        }
    }
}
