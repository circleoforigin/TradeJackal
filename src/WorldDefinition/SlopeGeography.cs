using System;
using TradeJackal.Spatial;

namespace TradeJackal.WorldDefinition;

public sealed class SlopeGeography(World world) : IElevation
{
    public double Height(Position x, Position z)
    {
        double px = x.Meter + x.Fraction;
        double pz = z.Meter + z.Fraction;

        double distance = Math.Sqrt(px * px + pz * pz);

        double elevation = world.Base;

        elevation += Rise(distance, 24, 8, 15);
        elevation += Rise(distance, 16, 8, 30);
        elevation += Rise(distance, 8, 4, 45);

        return elevation;
    }

    private static double Rise(
        double distance,
        double outerRadius,
        double width,
        double angle)
    {
        double length = Math.Clamp(
            outerRadius - distance, 0, width);

        return length * Math.Tan(angle * Math.PI / 180.0);
    }
}