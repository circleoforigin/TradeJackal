using System;
using TradeJackal.Spatial;

namespace TradeJackal.WorldDefinition;

public record World(int Seed, double Base, double Variation, int Scale);
public interface IElevation
{
    double Height(Position x, Position z);
}

public sealed class Geography(World world) : IElevation
{
    double Value(long x, long z)
    {
        unchecked
        {
            ulong h = (ulong)x * 0x9E3779B97F4A7C15UL ^ (ulong)z * 0xD1B54A32D192ED03UL ^ (uint)world.Seed;
            h = (h ^ (h >> 30)) * 0xBF58476D1CE4E5B9UL;
            h = (h ^ (h >> 27)) * 0x94D049BB133111EBUL;
            return (h ^ (h >> 31)) / (double)long.MaxValue - 1;
        }
    }

    static double Mix(double a, double b, double t) => a + (b - a) * t * t * (3 - 2 * t);

    public double Height(Position x, Position z)
    {
        int s = world.Scale;
        long i = Grid.Divide(x.Meter, s), j = Grid.Divide(z.Meter, s);
        double u = (Grid.Mod(x.Meter, s) + x.Fraction) / s;
        double v = (Grid.Mod(z.Meter, s) + z.Fraction) / s;
        return world.Base + world.Variation * Mix(
            Mix(Value(i, j), Value(i + 1, j), u), Mix(Value(i, j + 1), Value(i + 1, j + 1), u), v);
    }
}
