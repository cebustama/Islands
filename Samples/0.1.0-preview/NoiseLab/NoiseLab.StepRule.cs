// PL-14, step 5d: what a step costs. Research and numbers: Documentation~/research/2026-12-21-walking-cost-water-and-current.md.
//
// The one place where «ground + thing + water → can one step there, how, and in how many seconds» is decided. It reads only what a
// cell of a tile keeps (type, thing, metres of water, the current, the height), so that whoever walks over the tiles, here or in
// another assembly, asks the same rule. Only + − × ÷ in double, and whole milliseconds out: the same on every machine.
//
// - On land: Tobler's hiking function off a path, exp(3.5 |S + 0.05|) seconds a metre (S: rise over run; 0.84 m/s on the flat),
//   times what the ground and the thing on it take.
// - Water under 1.2 m is waded, the slower the deeper and the faster it runs. From 1.2 m, or where depth × speed passes 0.8 m²/s
//   (an adult loses the footing), one swims: 0.4 m/s, and the current carries the swimmer.
// - The trunk of a large tree and a large boulder block the way.
public static class StepRule
{
    public const byte Walk = 0, Wade = 1, Swim = 2, Blocked = 3;
    public static readonly string[] Names = { "walking", "wading", "swimming", "blocked" };

    public const double WadeTop = 1.2;     // metres of water an adult still wades (Cox, Shand & Blacka 2010)
    public const double SweptFrom = 0.8;   // m²/s of depth × speed: «dangerous to most» adults from here (the same; 0.4 is safe, 1.2 the most seen)
    public const double SwimSpeed = 0.4;   // m/s: a recreational swimmer, sustained (0.35 clothed, 0.41 not: Eur J Appl Physiol 2015, through a search summary)
    public const double WadeSlows = 1.9;   // per metre of water: at 0.35 m the speed is 0.6 of dry ground's (Li et al.: −39 to −45 %; the rest of the curve is ours)
    public const double SlopeMost = 1.0;   // rise over run from which a step costs no more (ours: Tobler gives no limit)
    public const int LeastMs = 1000;       // the least a metre takes, in milliseconds: exp(0), going down 2.9° on plain ground

    // Seconds over the same ground against pavement (de Gruchy, Caswell & Edwards 2017, read): lawn 1.03, loose sand 1.19, broken
    // ground 1.24, tall grassland 1.35, bog 1.79. Forest, rock and snow are ours (snow: Soule & Goldman's 1.6 is of energy, not of time).
    static readonly double[] Ground = { 1.0, 1.0, 1.19, 1.24, 1.79, 1.79, 1.0, 1.03, 1.35, 1.2, 1.3, 1.6, 1.79 }; // by CellJob's types
    // What stands on the cell, all ours: a crown overhead costs nothing; a thicket of quila is the worst a walker of the south meets.
    static readonly double[] Thing = { 1.0, 1.0, 1.0, 1.0, 1.0, 1.5, 1.5, 1.5, 1.5, 2.0, 1.1, 1.1, 3.0, 1.0, 1.5, 1.0 }; // by CoverRule's kinds

    // How one is on a cell. depth: metres of water (a bar of a river: under 0); speed: m/s of its current.
    public static byte Mode(byte type, byte thing, double depth, double speed)
    {
        int kind = thing & CoverRule.KindBits, level = thing >> CoverRule.LevelShift & 3;
        if (level == 0 && kind == CoverRule.Boulder) return Blocked;
        if (level == 0 && (thing & CoverRule.Middle) != 0 && (kind == CoverRule.Broadleaf || kind == CoverRule.Conifer || kind == CoverRule.Palm || kind == CoverRule.Riverside)) return Blocked;
        if (type > CellJob.Shallow || depth <= 0.0) return Walk;
        return depth >= WadeTop || depth * speed >= SweptFrom ? Swim : Wade;
    }

    // How many times longer than on a pavement: the ground and what stands on it.
    public static double Rough(byte type, byte thing) => Ground[type] * Thing[thing & CoverRule.KindBits];

    // Milliseconds of a step of `run` metres that ends on such a cell, `rise` metres higher. 0 = no step.
    public static int Milliseconds(byte mode, byte type, byte thing, double depth, double speed, double rise, double run)
    {
        double seconds;
        switch (mode)
        {
            case Walk:
                double slope = rise / run + 0.05;
                seconds = run * Exp(3.5 * System.Math.Min(SlopeMost, slope < 0.0 ? -slope : slope)) * Ground[type] * Thing[thing & CoverRule.KindBits];
                break;
            case Wade: seconds = run * Exp(0.175) * (1.0 + WadeSlows * depth) * (1.0 + depth * speed / SweptFrom); break;
            case Swim: seconds = run / SwimSpeed; break;
            default: return 0;
        }
        return (int)(seconds * 1000.0 + 0.5);
    }

    // What a planner counts for the same step: swimming against a current is worth avoiding, the more the faster it runs.
    public static int PlanMilliseconds(byte mode, int ms, double speed) => mode == Swim ? (int)(ms * (1.0 + speed / SwimSpeed) + 0.5) : ms;

    // e to the x, for x from 0 to 4, with + × ÷ alone: the series of x / 32, squared five times (error under 1e-12 of the value).
    public static double Exp(double x)
    {
        double y = x / 32.0, e = 1.0 + y * (1.0 + y / 2.0 * (1.0 + y / 3.0 * (1.0 + y / 4.0 * (1.0 + y / 5.0 * (1.0 + y / 6.0 * (1.0 + y / 7.0 * (1.0 + y / 8.0)))))));
        e *= e; e *= e; e *= e; e *= e; e *= e;
        return e;
    }
}
