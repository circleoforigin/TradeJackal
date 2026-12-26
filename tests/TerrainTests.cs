using System;
using System.Linq;
using System.Numerics;
using System.Collections.Generic;
using TradeJackal.Spatial;
using TradeJackal.WorldDefinition;
using TradeJackal.Terrain;

namespace TradeJackal.Tests;

public static class TerrainTests
{
    public static void Check(bool ok, string test)
    {
        if (!ok) throw new Exception(test);
    }

    public static void Run()
    {
        const long far = 1L << 55;
        CheckGrades();
        var world = new World(35, 0, 5, 13);
        foreach (IElevation geo in new IElevation[] { new Geography(world), new ProceduralGeography(world) })
        foreach (int r in new[] { 1, 2, 3, 5, 6 })
        {
            Grid g = new(4, r);
            foreach (long m in new[] { -far, -4L, 0, 4, far })
            {
                var p = new Position(m, -0.01);
                Check(g.Voxel(p) == m * r - 1 && g.Chunk(g.Voxel(p)) == m / 4 - 1 &&
                    g.Local(g.Voxel(p)) == g.Cells - 1, "negative offset");
                Check(g.Chunk(m * r) == m / 4 && g.Local(m * r) == 0, "boundary");
                Check(Math.Abs(p.RelativeTo(m) + 0.01) < 1e-12, "fraction");
                for (long v = m * r - 10; v < m * r + 10; v++)
                    Check(g.Voxel(g.Global(v)) == v, "round trip");

                var generator = new Generator(g, geo);
                long x = m / 4 - 1;
                var left = generator.Column(x, -1);
                var right = generator.Column(x + 1, -1);
                var repeat = new Generator(g, geo).Column(x, -1);
                foreach (var (key, s) in left)
                    Check(s.Points.SequenceEqual(repeat[key].Points) &&
                          s.Indices.SequenceEqual(repeat[key].Indices) &&
                          s.Normals.SequenceEqual(repeat[key].Normals), "determinism");

                HashSet<(Vector3, Vector3, Vector3)> Border(Dictionary<Address, Surface> chunks, float edge)
                {
                    var result = new HashSet<(Vector3, Vector3, Vector3)>();
                    foreach (var (key, s) in chunks)
                        for (int i = 0; i < s.Points.Count; i++)
                        {
                            var point = s.Points[i];
                            if (point.X != edge) continue;
                            var uv = g.Phase(key, 64) + point;
                            uv.X %= 64;
                            uv.Y %= 64;
                            uv.Z %= 64;
                            result.Add((new(0, point.Y + key.Y * 4, point.Z), s.Normals[i], uv));
                        }
                    return result;
                }
                var seam = Border(left, 4);
                var adjacent = Border(right, 0);
                Check(seam.Count >= g.Cells + 1 && seam.SetEquals(adjacent),
                    $"seam {r} {m}: {seam.Except(adjacent).FirstOrDefault()} vs {adjacent.Except(seam).FirstOrDefault()}");
                if (geo is Geography)
                    Check(left.Values.SelectMany(s => s.Points).Select(p => p.Y).Distinct().Count() > 1, "variation");
            }
        }
        Cavity();
    }

    static void CheckGrades()
    {
        var world = new World(42, 0, 6, 22);
        var field = new ProceduralGeography(world);
        var other = new ProceduralGeography(world with { Seed = 43 });
        var grades = new HashSet<int>();
        const double h = 0.00001;
        foreach (long origin in new[] { 0L, 1L << 55, -(1L << 55) })
        {
            bool changed = false, hill = false, valley = false;
            for (int i = -64; i <= 64; i++)
            for (int j = -64; j <= 64; j++)
            {
                double At(double x, double z) => field.Height(new(origin + i, x), new(origin + j, z));
                double y = At(0, 0);
                changed |= y != other.Height(new(origin + i), new(origin + j));
                hill |= y > 0;
                valley |= y < 0;
                double dx = (At(h, 0) - y) / h, dz = (At(0, h) - y) / h;
                double bx = (y - At(-h, 0)) / h, bz = (y - At(0, -h)) / h;
                Check(new[] { dx, dz, bx, bz }.All(d => Math.Abs(d) < 3.733), "continuous elevation");
                // Skip stencils straddling a crease.
                if (Math.Abs(dx - bx) + Math.Abs(dz - bz) > 0.001) continue;
                dx = (dx + bx) / 2;
                dz = (dz + bz) / 2;
                double angle = Math.Atan(Math.Sqrt(dx * dx + dz * dz)) * 180 / Math.PI;
                int grade = (int)Math.Round(angle / 15) * 15;
                Check(Math.Abs(angle - grade) < 0.02, $"unexpected grade {angle}");
                grades.Add(grade);
            }
            Check(changed && hill && valley, "seeded relief");
        }
        Check(grades.SetEquals(new[] { 0, 15, 30, 45, 60, 75 }), "grade coverage");
    }

    static void Cavity()
    {
        // Positive outside a hollow sphere. No elevation provider or surface-band selection.
        float Density(Address p) => p.X * p.X + p.Y * p.Y + p.Z * p.Z - 10.5f;
        var builder = new MarchingCubes(Density, default, 1);
        for (int x = -4; x < 4; x++)
            for (int y = -4; y < 4; y++)
                for (int z = -4; z < 4; z++) builder.Cell(new(x, y, z));
        var s = builder.Mesh;
        var counts = new Dictionary<(int, int), int>();
        for (int i = 0; i < s.Indices.Count; i++)
        {
            int a = s.Indices[i], b = s.Indices[i % 3 == 2 ? i - 2 : i + 1];
            var edge = a < b ? (a, b) : (b, a);
            counts[edge] = counts.GetValueOrDefault(edge) + 1;
        }
        Check(counts.Count > 0 && counts.Values.All(n => n == 2), "closed cavity");
        Check(s.Points.Any(p => p.Y > 3) && s.Points.Any(p => p.Y < -3) &&
            s.Points.Zip(s.Normals).All(pair => Vector3.Dot(pair.First, pair.Second) < 0), "cavity walls");
    }
}
