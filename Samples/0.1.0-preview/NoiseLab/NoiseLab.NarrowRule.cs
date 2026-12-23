using Unity.Mathematics;

// PL-14, R1 and R2: how a river narrows, runs and turns back on itself at a gorge. Research and prototype:
// Documentation~/research/2026-12-23-river-reach.md (narrows.py for the numbers of the planet, eddy.py for the eddy).
// No state. Only + − × ÷ and √, so that Burst and plain C# give the same bits. Used by RiverBedJob, pixel by pixel.
//
// - s is the place along the river from the entrance of the gorge, in riffles (6 widths each); the gorge ends at Long.
// - The width is c times 5 √Q; the depth, that of the river ÷ c ÷ k; the mean speed, that of the river × k. So Q = width × depth × speed.
// - k is over 1 in the rapid (the last half of the gorge) and under 1 in the pool after it.
// - Past the gorge the river widens at once and the water along the banks turns back: an eddy, stronger the wider the step.
public static class NarrowRule
{
    public const double Riffle = 6.0;                       // widths in one
    public const double Every = 10.0, Long = 2.0;           // riffles: 60 widths with one gorge at most, 12 widths long
    public const double Early = 0.5, Room = 6.0, After = 3.2; // where in its 60 widths a gorge may begin, and what it needs past its entrance
    public const double Least = 0.3, Most = 1.2;            // of 5 √Q
    public const double GorgeLeast = 0.35, GorgeMore = 0.25; // of the width there: 0.35 to 0.60
    const double Entrance = 0.4, Exit = 0.12;               // riffles in which it closes and opens
    const double Faster = 2.2, Froude = 0.7;                // the rapid against the river, and its limit over √(g depth)
    const double PoolDeeper = 0.65;                         // the pool is 1.65 times as deep
    const double EddyFrom = 0.40, EddyWide = 0.35;          // of the half width: where it begins to slow, and in how much
    const double EddyMean = 0.29993255859374995, EddyInner = 0.878173828125; // G(1) and F(EddyFrom + EddyWide), of eddy.py
    const double EddyLong = 12.0, EddyStep = 0.2, EddyFades = 0.35; // lengths per step of the bank (4 to 12) and the last share of it, in which it dies, and the step, in widths, that makes all of it

    public struct At
    {
        public double c, dc;      // width ÷ 5 √Q, and how it changes per riffle
        public double k;          // speed ÷ the river's
        public double calm;       // 0 = a river with its bars and riffles; 1 = rock on both sides
        public double white;      // 0 to 1: broken water
        public double eddy, dEddy; // 0 to 1, and per riffle
        public double back;       // what the water by the bank loses of the jet: 1.17 = it runs back at 0.17 of it
    }

    static double Step(double x) { x = math.clamp(x, 0.0, 1.0); return x * x * (3.0 - 2.0 * x); }
    static double Slope(double x) => x <= 0.0 || x >= 1.0 ? 0.0 : 6.0 * x * (1.0 - x);

    // How narrow a river is with no gorge: against the slope of the planet's rivers with this water, and by how hard the rock is.
    // The slope of reference, 0.0155 Q^(−3/8), is the fit of the research (0.013 Q^−0.35) with an exponent that a root can give.
    public static double Smooth(double slope, double q, double hard, out double steep)
    {
        double r = math.sqrt(math.sqrt(math.sqrt(q)));
        steep = math.clamp(slope * r * r * r / 0.0155, 0.1, 10.0); // the flattest cells are the step of the filling, not a slope
        double eighth = math.sqrt(math.sqrt(math.sqrt(steep)));
        return math.clamp((1.12 - 0.25 * hard) / (eighth * math.sqrt(eighth)), Least, Most); // steep^(−3/16): Finnegan et al. 2005
    }

    // The share of the places that have a gorge (ours).
    public static double Chance(double steep, double hard) => math.clamp(0.35 * (hard + 0.2) * math.min(steep, 2.0) / 2.0, 0.0, 0.4);

    // smooth: of Smooth. gorge: of the width in the gorge, 0 = none here. u, h: mean speed and depth of the river as it was.
    public static At Of(double s, double smooth, double gorge, double narrows, double rapids, double u, double h, double back)
    {
        var at = new At { c = 1.0 + narrows * (smooth - 1.0), k = 1.0, back = back };
        if (gorge <= 0.0 || s <= -Entrance || s >= After) return at;
        double open = at.c, into = (s + Entrance) / Entrance, outOf = (s - Long) / Exit;
        double g = Step(into) * (1.0 - Step(outOf)), dg = Slope(into) / Entrance * (1.0 - Step(outOf)) - Step(into) * Slope(outOf) / Exit;
        double full = smooth * (1.0 - (1.0 - gorge) * g);
        at.c = 1.0 + narrows * (math.max(Least, full) - 1.0);
        at.dc = full > Least ? -narrows * smooth * (1.0 - gorge) * dg : 0.0;
        at.calm = g * narrows;
        if (rapids <= 0.0) return at;
        double fast = Step((s - 1.0) / 0.25) * (1.0 - Step((s - 1.9) / 0.3)), pool = Step((s - 2.05) / 0.2) * (1.0 - Step((s - 2.35) / 0.6));
        double most = math.min(Faster, math.max(1.0, Froude * math.sqrt(9.81 * h / at.c) / u));
        at.k = (1.0 + rapids * fast * (most - 1.0)) / (1.0 + PoolDeeper * rapids * pool);
        at.white = rapids * fast;
        double step = 0.5 * (open - (1.0 + narrows * (math.max(Least, smooth * gorge) - 1.0)));
        if (step <= 0.0) return at;
        double length = EddyLong * step / 6.0, fades = EddyFades * length, begins = (s - Long) / 0.15, ends = (s - Long - 0.15 - length + fades) / fades, all = rapids * math.min(1.0, step / EddyStep);
        at.eddy = all * Step(begins) * (1.0 - Step(ends));
        at.dEddy = all * (Slope(begins) / 0.15 * (1.0 - Step(ends)) - Step(begins) * Slope(ends) / fades);
        return at;
    }

    // The current at a share a of the half width (−1 to 1, over 0 to the left), against the mean speed there: along the river and to
    // its left. nominal: 5 √Q, the width a riffle is counted in; wide: the width here. What goes back along the banks goes down the
    // middle: each section carries the same water, and what one section turns is what the next one lacks.
    public static void Current(in At at, double a, double nominal, double wide, out double along, out double left)
    {
        double b = math.min(1.0, math.abs(a));
        along = 1.0;
        double turned = 0.0;
        if (at.eddy > 0.0 || at.dEddy != 0.0)
        {
            double t = math.clamp((b - EddyFrom) / EddyWide, 0.0, 1.0), t3 = t * t * t, b2 = b * b, b4 = b2 * b2;
            double jet = 1.0 / (1.0 - at.back * at.eddy * EddyMean), all = b * (1.25 - 0.25 * b4); // all: the water from the middle to b, with no eddy
            double slow = t3 * (0.42629999999999996 + t * (-0.24255000000000002 + t * (-0.015189999999999992 + t * (0.0021437499999999985 + t * (0.005761328125 + t * 0.0016413085937499994)))));
            if (b > EddyFrom + EddyWide) slow += all - EddyInner;
            along = jet * (1.0 - at.back * at.eddy * t * t * (3.0 - 2.0 * t));
            turned = -0.5 * wide * at.back * at.dEddy / (6.0 * nominal) * jet * (jet * EddyMean * (all - at.back * at.eddy * slow) - slow) / math.max(0.05, 1.25 * (1.0 - b4));
        }
        left = along * b * at.dc / 12.0 + turned; // the banks open by dc × nominal in 6 × nominal metres, half to each side
        if (a < 0.0) left = -left;
    }
}
