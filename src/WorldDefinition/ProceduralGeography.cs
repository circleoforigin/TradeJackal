using System;
using TradeJackal.Spatial;

namespace TradeJackal.WorldDefinition;

// The distance to a segment has unit gradient away from the segment.
// Each profile therefore controls grade independently of ridge orientation.
public sealed class ProceduralGeography(World world) : IElevation
{
    static readonly double[] Grades = Array.ConvertAll(new[] { 15, 30, 45, 60, 75 },
        angle => Math.Tan(angle * Math.PI / 180));

    struct Stream(ulong state)
    {
        public double Next()
        {
            unchecked
            {
                ulong h = state += 0x9E3779B97F4A7C15UL;
                h = (h ^ (h >> 30)) * 0xBF58476D1CE4E5B9UL;
                h = (h ^ (h >> 27)) * 0x94D049BB133111EBUL;
                return ((h ^ (h >> 31)) >> 11) / 9007199254740992d;
            }
        }
    }

    public double Height(Position x, Position z)
    {
        int s = world.Scale;
        long ix = Grid.Divide(x.Meter, s), iz = Grid.Divide(z.Meter, s);
        double u = Grid.Mod(x.Meter, s) + x.Fraction;
        double v = Grid.Mod(z.Meter, s) + z.Fraction;
        double hill = 0, ceiling = double.PositiveInfinity;

        // Centers stay in their own cells. Reach <= (0.45 + 0.80) * s,
        // so features entering or leaving this neighborhood have no influence.
        for (int i = -2; i <= 2; i++)
        for (int j = -2; j <= 2; j++)
        {
            var random = new Stream(unchecked(
                (ulong)(ix + i) * 0xD1B54A32D192ED03UL +
                (ulong)(iz + j) * 0x94D049BB133111EBUL +
                (uint)world.Seed * 0xBF58476D1CE4E5B9UL));
            double dx = u - (i + random.Next()) * s;
            double dz = v - (j + random.Next()) * s;
            double half = random.Next() * 0.45 * s;
            double radius = (0.42 + random.Next() * 0.38) * s;
            if (dx * dx + dz * dz >= (half + radius) * (half + radius)) continue;

            var (sin, cos) = Math.SinCos(random.Next() * Math.PI);
            double along = Math.Clamp(dx * cos + dz * sin, -half, half);
            dx -= along * cos;
            dz -= along * sin;
            double inward = radius - Math.Sqrt(dx * dx + dz * dz);
            if (inward <= 0) continue;

            bool valley = random.Next() < 0.0;
            double rise = Profile(inward, radius, ref random);
            double limit = world.Variation * (0.55 + 0.45 * random.Next());
            if (valley)
                ceiling = Math.Min(ceiling, Math.Max(-limit, world.Variation - rise));
            else
                hill = Math.Max(hill, rise);
        }
        return world.Base + Math.Min(hill, ceiling);
    }

    static double Profile(double d, double radius, ref Stream random)
{
    double foot = radius * 0.30;
    double flank = radius * 0.35;
    double shoulder = radius * 0.30;

    return Grades[0] * Math.Clamp(d, 0, foot)
         + Grades[1] * Math.Clamp(d - foot, 0, flank)
         + Grades[0] * Math.Clamp(d - foot - flank, 0, shoulder);
}
}
