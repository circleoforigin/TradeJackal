using System;
using System.Numerics;

namespace TradeJackal.Spatial;

public readonly record struct Address(long X, long Y, long Z)
{
    public static Address operator +(Address a, Address b) =>
        checked(new(a.X + b.X, a.Y + b.Y, a.Z + b.Z));
}

public readonly record struct Position
{
    public long Meter { get; }
    public double Fraction { get; }

    public Position(long meter, double offset = 0)
    {
        var floor = Math.Floor(offset);
        Meter = checked(meter + (long)floor);
        Fraction = Math.Min(Math.BitDecrement(1d), offset - floor);
    }

    public double RelativeTo(long origin) => checked(Meter - origin) + Fraction;
}

public readonly record struct WorldPoint(Position X, Position Y, Position Z)
{
    public Vector3 Local(Address origin) => new((float)X.RelativeTo(origin.X),
        (float)Y.RelativeTo(origin.Y), (float)Z.RelativeTo(origin.Z));
}

public sealed class Grid(int meters, int resolution)
{
    public int Meters { get; } = meters > 0 ? meters : throw new ArgumentOutOfRangeException();
    public int R { get; } = resolution > 0 ? resolution : throw new ArgumentOutOfRangeException();
    public int Cells => checked(Meters * R);

    public static long Divide(long n, int size) => n / size - (n % size < 0 ? 1 : 0);
    public static int Mod(long n, int size) => (int)((n % size + size) % size);
    public long Chunk(long voxel) => Divide(voxel, Cells);
    public int Local(long voxel) => Mod(voxel, Cells);
    public Position Global(long voxel)
    {
        int remainder = Mod(voxel, R);
        double f = remainder / (double)R;
        return new(Divide(voxel, R), f * R < remainder ? Math.BitIncrement(f) : f);
    }
    public long Voxel(Position p) => checked((long)((Int128)p.Meter * R +
        Math.Min(R - 1, (int)Math.Floor(p.Fraction * R))));
    public Address Origin(Address chunk) => checked(new(chunk.X * Meters, chunk.Y * Meters, chunk.Z * Meters));
    public Address Lattice(Address chunk) => checked(new(chunk.X * Cells, chunk.Y * Cells, chunk.Z * Cells));
    public Vector3 Phase(Address chunk, int period)
    {
        var o = Origin(chunk);
        return new(Mod(o.X, period), Mod(o.Y, period), Mod(o.Z, period));
    }
}
