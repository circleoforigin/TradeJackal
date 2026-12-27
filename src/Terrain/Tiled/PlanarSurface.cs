using System;
using System.Numerics;
using TradeJackal.WorldDefinition;

namespace TradeJackal.Terrain.Tiled;

// Relative values 0, 1 and 2 span one 0.5 m block. Two neighboring tiles
// can encode the same absolute height as the top and bottom of different blocks.
public readonly record struct SurfaceNode(byte Layer, byte Relative)
{
    public int Quarters => 2 * Layer + Relative;
}

public sealed class PlanarSurface : ITiledTerrain
{
    internal static ReadOnlySpan<int> Ring => [0, 1, 2, 5, 8, 7, 6, 3, 0];
    public TileSettings Settings { get; }
    readonly SurfaceNode[,,] nodes;
    readonly byte[,,] offsets;
    public long Bytes => nodes.LongLength * 2 + offsets.LongLength;
    public int Blocks { get; private set; }

    public PlanarSurface(TileSettings settings, IElevation? geography = null)
    {
        settings.Validate();
        Settings = settings;
        geography ??= settings.Geography();
        nodes = new SurfaceNode[settings.Width, settings.Depth, 9];
        offsets = new byte[settings.Width, settings.Depth, 8];

        // Reserve part of the elevation range for discontinuous offsets.
        // Offsets follow contours without changing the grade of a facet.
        int cliffs = (int)Math.Round(settings.Variation * settings.Cragginess / 100d);
        int relief = settings.Variation - cliffs;
        int span = Math.Clamp(settings.Scale / 6, 1, Math.Clamp(relief / 2, 1, 4));
        int nx = (settings.Width + span - 1) / span;
        int nz = (settings.Depth + span - 1) / span;
        var anchors = new int[nx + 1, nz + 1];

        double Sample(double x, double z) =>
            Math.Clamp((geography.Height(new(0, x), new(0, z)) + 1) * 0.5, 0, 1);

        // Differences must be multiples of span in half-meter levels.
        // Then each half-meter horizontal step has integral quarter-meter rise.
        int phase = (int)Math.Round(Sample(0, 0) * relief) % span;
        for (int x = 0; x <= nx; x++)
            for (int z = 0; z <= nz; z++)
            {
                double desired = Sample(x * span, z * span) * relief;
                int band = Math.Clamp((int)Math.Round((desired - phase) / span), 0, (relief - phase) / span);
                anchors[x, z] = phase + band * span;
            }

        for (int x = 0; x < settings.Width; x++)
            for (int z = 0; z < settings.Depth; z++)
            {
                int i = x / span, j = z / span;
                Fit(x, z, span, anchors[i, j], anchors[i + 1, j], anchors[i, j + 1], anchors[i + 1, j + 1]);
                int shelves = Math.Max(1, cliffs / 3);
                int low = int.MaxValue, high = 0;
                for (int t = 0; t < 8; t++)
                {
                    var a = Point(x, z, 4);
                    var b = Point(x, z, Ring[t]);
                    var c = Point(x, z, Ring[t + 1]);
                    var center = (a + b + c) / 3;
                    // At high cragginess the base can be entirely flat.
                    // Snap break elevations to whole layers so diagonal contours
                    // pass through block corners instead of alternating half edges.
                    int band = 0;
                    if (relief >= 2 * span)
                    {
                        while (band < shelves && center.Y * 2 >= Math.Round((band + 0.5) * relief / shelves))
                            band++;
                    }
                    else band = (int)Math.Round(Sample(center.X, center.Z) * shelves);
                    int shift = (int)Math.Round((double)band * cliffs / shelves);
                    offsets[x, z, t] = (byte)shift;
                    low = Math.Min(low, shift + (int)(Math.Min(a.Y, Math.Min(b.Y, c.Y)) * 2));
                    high = Math.Max(high, shift + (int)Math.Ceiling(Math.Max(a.Y, Math.Max(b.Y, c.Y)) * 2));
                }
                Blocks += Math.Max(1, high - low);
            }
    }

    void Fit(int x, int z, int span, int a, int b, int c, int d)
    {
        // Split along the more level diagonal. Reflect X so the same two
        // barycentric plane equations cover either orientation.
        bool reflect = Math.Abs(a - d) < Math.Abs(b - c);
        if (reflect) (a, b, c, d) = (b, a, d, c);
        Span<int> heights = stackalloc int[9];
        int low = int.MaxValue;
        for (int k = 0; k < 9; k++)
        {
            int u = 2 * (x % span) + k % 3, v = 2 * (z % span) + k / 3;
            int size = 2 * span;
            if (reflect) u = size - u;
            int q = u + v <= size
                ? 2 * a + ((b - a) * u + (c - a) * v) / span
                : 2 * d + ((c - d) * (size - u) + (b - d) * (size - v)) / span;
            heights[k] = q;
            low = Math.Min(low, q);
        }
        int bottom = low / 2;
        for (int k = 0; k < 9; k++)
        {
            int layer = Math.Max(bottom, (heights[k] - 1) / 2);
            nodes[x, z, k] = new((byte)layer, (byte)(heights[k] - 2 * layer));
        }
    }

    public TileMesher BuildMesh() => TileMesher.FromPlanes(this);
    public int Offset(int x, int z, int sector) => offsets[x, z, sector];
    public SurfaceNode Node(int x, int z, int k) => nodes[x, z, k];
    public Vector3 Point(int x, int z, int k) =>
        new(x + k % 3 * 0.5f, Node(x, z, k).Quarters * 0.25f, z + k / 3 * 0.5f);
}
