using System;
using TradeJackal.WorldDefinition;

namespace TradeJackal.Terrain.Tiled;

public sealed record TileSettings(int Width = 80, int Depth = 80, int Variation = 20,
    int Cragginess = 25, int Scale = 20, int Seed = 42)
{
    internal IElevation Geography() => new Geography(new(Seed, 0, 1, Scale));

    public void Validate()
    {
        if (Width is < 1 or > 160 || Depth is < 1 or > 160 || Variation is < 0 or > 48 ||
            Cragginess is < 0 or > 100 || Scale is < 2 or > 160 ||
            Width * Depth * (Variation + 1) > 600_000)
            throw new ArgumentOutOfRangeException(nameof(Width), "Reduce dimensions or relief (600,000 block limit).");
    }
}

// Bit y is occupancy at plane y. Neighboring blocks reference the same bits.
public sealed class TileVolume : ITiledTerrain
{
    public TileSettings Settings { get; }
    readonly ulong[,] columns;
    public long Bytes => columns.LongLength * sizeof(ulong);
    public int Blocks => Settings.Width * Settings.Depth * (Settings.Variation + 1);

    public TileVolume(TileSettings settings)
    {
        settings.Validate();
        Settings = settings;
        columns = new ulong[2 * settings.Width + 1, 2 * settings.Depth + 1];
        var geography = settings.Geography();
        for (int x = 0; x <= 2 * settings.Width; x++)
            for (int z = 0; z <= 2 * settings.Depth; z++)
            {
                double height = geography.Height(new(0, x * 0.5), new(0, z * 0.5));
                int level = Terrace((height + 1) * 0.5 * settings.Variation, settings);
                columns[x, z] = (1UL << (level + 1)) - 1;
            }
    }

    // Blend toward broader shelves before rounding. Anchor both range endpoints.
    static int Terrace(double level, TileSettings settings)
    {
        int bands = Math.Max(1, settings.Variation / 5);
        if (settings.Variation == 0) return 0;
        double step = (double)settings.Variation / bands;
        double shelf = Math.Round(level / step) * step;
        return (int)Math.Round(level + (shelf - level) * Math.Sqrt(settings.Cragginess / 100d));
    }

    public TileMesher BuildMesh() => new(this);

    public int Mask(int x, int y, int z)
    {
        int mask = 0;
        for (int j = 0; j < 3; j++)
            for (int i = 0; i < 3; i++)
            {
                int node = j * 3 + i;
                int bits = (int)((columns[x * 2 + i, z * 2 + j] >> y) & 3);
                mask |= (bits & 1) << node | (bits >> 1) << (node + 9);
            }
        return mask;
    }
}
