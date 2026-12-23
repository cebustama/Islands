using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// PL-14: what one knows of another. Research, prototype and what Claudio decided: Documentation~/research/2026-12-22-senses-and-behaviour.md
// and 2026-12-23-senses-view-and-guanaco.md. The same rule for who plays and for an animal.
//
// - Each sense is a reach in metres. While the other is nearer than the reach, the certainty grows, the faster the farther inside; if
//   not, it fades. No dice. From Hint, «there is something»; from Sure, «I know it is there».
// - An animal is a row of numbers (Species). A new one is another row.
// - Only + − × ÷ and roots, and StepRule.Exp: the same on every machine. So loudness is an amplitude (10^(dB/20)) and not decibels, and
//   a field of view is a cosine.
// - The numbers of the grounds and of the animals are ours, for a window of 76 m: a real guanaco runs from a car at 354 m (Cappa et al. 2017).
public struct Species
{
    public double sight;    // m by day, of someone who walks in the open
    public bool nightEyes;  // sees by the root of the light: at night far better than a person
    public double field;    // cosine of the angle to each side beyond which it does not see while it moves
    public double hears;    // times what a person does
    public double nose;     // m, with a good wind
    public double treads;   // times the noise of a person's steps
    public double size;     // how much of it there is to see, a person = 1
    public double speed;    // times a person's
    public double memory;   // s until it forgets
    public double eye;      // m over the ground
    public double fears;    // 0 to 1: a person

    public static readonly Species Person = new Species { sight = 150, nightEyes = false, field = -0.17365, hears = 1.0, nose = 2.0, treads = 1.0, size = 1.0, speed = 1.0, memory = 60, eye = 1.6 };
    public static readonly Species Guanaco = new Species { sight = 75, nightEyes = true, field = -0.90631, hears = 2.51, nose = 45, treads = 1.26, size = 1.1, speed = 1.35, memory = 40, eye = 1.6, fears = 0.7 };
}

public static class SenseRule
{
    public const double Hint = 25.0, Sure = 75.0, Tick = 0.5;     // of 100; s between two looks
    public const byte Still = 0, Sneak = 1, Walk = 2, Run = 3;    // how one goes
    public static readonly string[] GaitNames = { "still", "sneak", "walk", "run" };
    public const byte None = 0, Sees = 1, Hears = 2, Smells = 3, Told = 4;

    // How much one shows, sounds and takes, by how one goes.
    public static double Shows(byte gait) => gait == Still ? 0.35 : gait == Sneak ? 0.5 : gait == Run ? 1.6 : 1.0;
    public static double Sounds(byte gait) => gait == Still ? 0.0 : gait == Sneak ? 0.316 : gait == Run ? 3.16 : 1.0; // −10 and +10 dB
    public static double Takes(byte gait) => gait == Sneak ? 2.0 : gait == Run ? 0.45 : 1.0;                          // times as long, a step on dry ground

    // Milliseconds of a step of who walks. In water one can go carefully, not faster; swimming, there is one way.
    public static int Paced(int ms, byte mode, byte gait) =>
        gait == Walk || gait == Still || mode == StepRule.Swim || mode == StepRule.Wade && gait == Run ? ms : (int)(ms * Takes(gait) + 0.5);

    // METs of running, the ACSM equation: it also says why nobody runs for long.
    public static double RunEffort(double slope, double metres, double seconds)
    {
        double perMinute = 60.0 * metres / math.max(0.1, seconds);
        return 1.0 + perMinute * (0.2 + 0.9 * math.max(0.0, slope)) / 3.5;
    }
    public const double SneakEffort = 1.0; // METs more than walking as slowly: bent down (ours)

    // ---- The ground: how much of a look goes on past a cell, how much of who stands in it shows (upright, bent down), how loud a step is.

    public static double Lets(byte type, byte thing)
    {
        if (StepRule.Mode(type, thing, 0.0, 0.0) == StepRule.Blocked) return 0.0;
        double ground = type == CellJob.Forest ? 0.97 : type == CellJob.Scrub ? 0.98 : type == CellJob.Marsh ? 0.99 : 1.0;
        switch (thing & CoverRule.KindBits)
        {
            case CoverRule.Bamboo: return 0.35;
            case CoverRule.Shrub: case CoverRule.Nalca: return 0.7;
            case CoverRule.Reeds: return 0.75;
            case CoverRule.Boulder: case CoverRule.Puya: case CoverRule.Cactus: return 0.85;
            case CoverRule.Broadleaf: case CoverRule.Conifer: case CoverRule.Palm: case CoverRule.Riverside: return (thing >> CoverRule.LevelShift & 3) == 0 ? ground : 0.85; // under a crown one sees; a young tree is in the way
            case CoverRule.Tussock: return 0.96;
            default: return ground;
        }
    }

    public static double Cover(byte type, byte thing, bool low)
    {
        switch (thing & CoverRule.KindBits)
        {
            case CoverRule.Bamboo: return low ? 0.1 : 0.35;
            case CoverRule.Nalca: return low ? 0.15 : 0.5;
            case CoverRule.Shrub: case CoverRule.Reeds: return low ? 0.25 : 0.6;
            case CoverRule.Boulder: case CoverRule.Puya: return low ? 0.35 : 0.8;
            case CoverRule.Tussock: return low ? 0.4 : 0.9;
        }
        return type == CellJob.Forest ? (low ? 0.7 : 0.9) : type == CellJob.Scrub ? (low ? 0.5 : 0.85) : type <= CellJob.Shallow ? (low ? 0.6 : 0.9) : low ? 0.75 : 1.0;
    }

    // At a metre, a person walking: grass 34 dB, tussocks 38, scrub 44, litter 48, water 50, bamboo 52.
    public static double Loud(byte type, byte thing)
    {
        double ground;
        switch (type)
        {
            case CellJob.Deep: case CellJob.Shallow: ground = 316.2; break;
            case CellJob.Sand: ground = 39.8; break;
            case CellJob.Gravel: case CellJob.Marsh: ground = 199.5; break;
            case CellJob.Mud: ground = 100.0; break;
            case CellJob.Bare: ground = 63.1; break;
            case CellJob.Scrub: ground = 100.0; break;
            case CellJob.Forest: ground = 251.2; break;
            case CellJob.Snow: case CellJob.Bog: ground = 125.9; break;
            default: ground = 50.1; break; // grass, rock
        }
        int kind = thing & CoverRule.KindBits;
        double on = kind == CoverRule.Bamboo ? 398.1 : kind == CoverRule.Shrub || kind == CoverRule.Nalca || kind == CoverRule.Reeds ? 158.5 : kind == CoverRule.Tussock ? 79.4 : 0.0;
        return math.max(ground, on);
    }

    // What a guanaco finds to eat, 0 to 1, by its share in the droppings of Tierra del Fuego (Muñoz & Simonetti 2013): grasses 29 %, sedges 16,
    // shrubs 17, trees 15 and coirón 7. Which cell stands for each is ours.
    public static double Food(byte type, byte thing)
    {
        int kind = thing & CoverRule.KindBits;
        if (type <= CellJob.Shallow) return 0.0;
        double ground = type == CellJob.Grass ? 1.0 : type == CellJob.Marsh || type == CellJob.Bog ? 0.55 : type == CellJob.Scrub ? 0.6 : type == CellJob.Forest ? 0.3 : type == CellJob.Bare ? 0.1 : 0.0;
        return kind == CoverRule.Tussock ? 0.3 : kind == CoverRule.Shrub ? math.max(0.6, ground) : ground;
    }

    // ---- The light: by day 1, at sunset 0.35, with a full moon 0.12, dark 0.03.
    public static double Light(double sunUp, double moon)
    {
        double night = 0.03 + 0.09 * moon;
        if (sunUp >= HourRule.FullDay) return 1.0;
        if (sunUp >= 0.0) return 0.35 + 0.65 * sunUp / HourRule.FullDay;
        return math.max(night, 0.35 + (night - 0.35) * math.min(1.0, -sunUp / HourRule.Twilight));
    }

    // ---- The reaches, in metres

    public static double Sight(in Species o, in Species b, byte gait, double cover, double light) =>
        o.sight * (o.nightEyes ? math.sqrt(light) : light) * Shows(gait) * b.size * cover;

    // Is it inside the field of view of who faces (fx, fy)? Standing still one looks around.
    public static bool Faces(double field, bool still, double fx, double fy, double dx, double dy)
    {
        if (still) return true;
        double f = math.sqrt(fx * fx + fy * fy), d = math.sqrt(dx * dx + dy * dy);
        return f <= 0.0 || d <= 0.0 || (fx * dx + fy * dy) / (f * d) >= field;
    }

    // What there is to be heard anyway, as the square of an amplitude: the calm, the wind (m/s), the river; and one's own steps.
    public static double Calm(double wind) => 100.0 + 25.12 * StepRule.Exp(math.min(4.0, 0.50657 * wind));
    public const double RiverLoud = 1e5; // at a metre, running at 1 m/s: 50 dB; with the square of its speed (ours)
    public static double Hearing(in Species o, double loudness, double calm, double river, double ownSteps) =>
        loudness * o.hears / math.sqrt(calm + river + 0.158 * ownSteps * ownSteps);

    // A plume: long down the wind, narrow to the sides, next to nothing against it. (dx, dy): from who smells of something to the nose, m.
    public static double Smell(in Species o, double dx, double dy, double windX, double windY)
    {
        double u = math.sqrt(windX * windX + windY * windY);
        if (u < 0.5) return 0.2 * o.nose;
        double along = (dx * windX + dy * windY) / u, off = math.abs(dx * windY - dy * windX) / u;
        if (along <= 0.0) return 2.0;
        double by = off / (1.0 + 0.22 * along);
        return math.max(2.0, o.nose * math.min(1.0, u / 2.5) / (1.0 + math.max(0.0, u - 6.0) / 6.0) / StepRule.Exp(math.min(4.0, by * by)));
    }

    // ---- The line between two cells: what is left of a look, their own cells left out. Always from the same end, so that if I see you, you see
    // me. A rise of the ground over the straight line between both heads hides all of it.
    public interface IGround { void At(int x, int y, out double lets, out double height); }

    public static double Line<T>(ref T ground, int ax, int ay, double aHigh, int bx, int by, double bHigh) where T : struct, IGround
    {
        if (ay > by || ay == by && ax > bx)
        {
            int x = ax, y = ay;
            double h = aHigh;
            ax = bx; ay = by; aHigh = bHigh;
            bx = x; by = y; bHigh = h;
        }
        int dx = bx - ax, dy = by - ay, steps = math.max(math.abs(dx), math.abs(dy));
        double left = 1.0;
        for (int s = 1; s < steps && left > 0.02; s++)
        {
            ground.At(ax + Near(dx * s, steps), ay + Near(dy * s, steps), out double lets, out double high);
            if (high > aHigh + (bHigh - aHigh) * s / steps) return 0.0;
            left *= lets;
        }
        return left;
    }

    // a / b to the nearest whole number, halves up; b over 0.
    static int Near(int a, int b)
    {
        int twice = 2 * a + b, q = twice / (2 * b);
        return twice < 0 && q * 2 * b != twice ? q - 1 : q;
    }
}

// What one sees of the ground of the window: 1 = seen.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct ViewJob : IJobFor
{
    [ReadOnly] public NativeArray<float> lets, height, lit; // of each cell; metres; light of the fires
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> seen;
    public int n, x, y;               // the window; who looks
    public double metres, eye, sight, field, light, faceX, faceY;
    public bool still;

    struct Ground : SenseRule.IGround
    {
        [ReadOnly] public NativeArray<float> lets, height;
        public int n;
        public void At(int x, int y, out double l, out double h) { l = lets[y * n + x]; h = height[y * n + x]; }
    }

    public const double Through = 0.12, Shin = 0.4; // how much of a look has to arrive; metres over the ground of what is looked at

    public void Execute(int j)
    {
        var ground = new Ground { lets = lets, height = height, n = n };
        double from = height[y * n + x] + eye;
        for (int i = 0; i < n; i++)
        {
            int k = j * n + i, dx = i - x, dy = j - y;
            double far = metres * math.sqrt((double)(dx * dx + dy * dy)), reach = 3.0 * sight * math.max(light, (double)lit[k]);
            bool sees = far <= math.max(2.5, reach) && (far <= 2.5 || SenseRule.Faces(field, still, faceX, faceY, dx, dy)) && SenseRule.Line(ref ground, x, y, from, i, j, height[k] + Shin) > Through;
            seen[k] = (byte)(sees ? 1 : 0);
        }
    }
}

// The dark over what is not seen.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct DarkJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<UnityEngine.Color32> pixels;
    [ReadOnly] public NativeArray<float> shade; // of each cell, 0 = as it is
    public int across, block;

    public void Execute(int y)
    {
        int row = y / block * across;
        for (int i = 0; i < across; i++)
        {
            float left = 1f - shade[row + i];
            if (left >= 1f) continue;
            for (int p = y * across * block + i * block, end = p + block; p < end; p++)
            {
                UnityEngine.Color32 c = pixels[p];
                pixels[p] = new UnityEngine.Color32((byte)(c.r * left), (byte)(c.g * left), (byte)(c.b * left), c.a);
            }
        }
    }
}
