using System;
using System.Collections.Generic;
using System.Diagnostics;
using TradeJackal.Spatial;
using TradeJackal.WorldDefinition;

namespace TradeJackal.Terrain;

public sealed class Generator(Grid grid, IElevation elevation)
{
    public long Evaluations { get; private set; }
    public long Potential { get; private set; }
    public double MeshMs { get; private set; }
    public long PeakSampleBytes { get; private set; }

    public Dictionary<Address, Surface> Column(long x, long z)
    {
        var start = grid.Lattice(new(x, 0, z));
        int n = grid.Cells;
        var heights = new double[n + 3, n + 3];
        for (int i = -1; i <= n + 1; i++)
            for (int k = -1; k <= n + 1; k++)
                heights[i + 1, k + 1] = elevation.Height(grid.Global(checked(start.X + i)),
                    grid.Global(checked(start.Z + k))) * grid.R;

        var samples = new Dictionary<Address, float>();
        float Sample(Address p)
        {
            if (samples.TryGetValue(p, out float v)) return v;
            Evaluations++;
            return samples[p] = (float)((heights[p.X - start.X + 1, p.Z - start.Z + 1] - p.Y) / grid.R);
        }

        var chunks = new Dictionary<Address, MarchingCubes>();
        var timer = Stopwatch.StartNew();
        for (int i = 1; i <= n; i++)
            for (int k = 1; k <= n; k++)
            {
                double a = heights[i, k], b = heights[i + 1, k], c = heights[i, k + 1], d = heights[i + 1, k + 1];
                long low = checked((long)Math.Ceiling(Math.Min(Math.Min(a, b), Math.Min(c, d))) - 1);
                long high = checked((long)Math.Ceiling(Math.Max(Math.Max(a, b), Math.Max(c, d))) - 1);
                for (long y = low; y <= high; y++)
                {
                    Address key = new(x, grid.Chunk(y), z);
                    if (!chunks.TryGetValue(key, out var builder))
                    {
                        builder = new(Sample, grid.Lattice(key), grid.R);
                        chunks.Add(key, builder);
                        Potential += checked((long)(n + 1) * (n + 1) * (n + 1));
                    }
                    builder.Cell(new(start.X + i - 1, y, start.Z + k - 1));
                }
            }
        MeshMs += timer.Elapsed.TotalMilliseconds;
        PeakSampleBytes = Math.Max(PeakSampleBytes, 8L * heights.Length + 4L * samples.Count);
        var result = new Dictionary<Address, Surface>();
        foreach (var (key, builder) in chunks)
            if (builder.Mesh.Indices.Count > 0) result.Add(key, builder.Mesh);
        return result;
    }
}
