using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
using TradeJackal.Terrain;
using TradeJackal.Terrain.Tiled;
using TradeJackal.Spatial;
using TradeJackal.WorldDefinition;
using V = System.Numerics.Vector3;
using static TradeJackal.Tests.TerrainTests;

namespace TradeJackal.Tests;

public static class TiledTests
{
    // Normalized elevation input through the same provider boundary as the lab.
    sealed class Plane(int dx, int dz) : IElevation
    {
        public double Height(Position x, Position z) =>
            (dx * x.RelativeTo(6) + dz * z.RelativeTo(6)) / 24.0;
    }

    public static void Planar(PlanarSurface map, TileMesher mesh, Node3D terrain)
    {
        var settings = map.Settings;
        var repeat = new PlanarSurface(settings).BuildMesh();
        Check(mesh.Grass.Points.SequenceEqual(repeat.Grass.Points) &&
              mesh.Dirt.Points.SequenceEqual(repeat.Dirt.Points), "repeat planar mesh");
        Verify(mesh, settings);
        Compare(terrain, mesh.Grass, 0, "72964E");
        Compare(terrain, mesh.Dirt, 1, "896747");
        foreach (var limits in new[] { new TileSettings(1,1,0), new TileSettings(17,13,48,80,2,-3),
                                       new TileSettings(29,23,2,50,128) })
            Verify(new PlanarSurface(limits).BuildMesh(), limits);
        foreach (int crags in new[] { 0, 25, 100 })
        {
            var s = settings with { Width = 31, Depth = 19, Scale = 6, Seed = -71, Cragginess = crags };
            var generated = new PlanarSurface(s).BuildMesh();
            Verify(generated, s);
            if (crags == 0) Check(generated.Dirt.Points.Count == 0, "no forced walls");
        }

        var test = new TileSettings(12, 12, 48, 0, 20);
        foreach (var (dx, dz) in new[] { (0, 0), (1, 0), (0, -1), (-1, 1), (1, 1), (2, 0), (0, -2), (2, 2) })
        {
            var surface = new PlanarSurface(test, new Plane(dx, dz));
            var fitted = surface.BuildMesh();
            Verify(fitted, test);
            Check(fitted.Dirt.Points.Count == 0, "unbroken plane");
            var normal = V.Normalize(new(-dx, 2, -dz));
            Check(fitted.Grass.Normals.All(n => V.Dot(normal, n) > 0.99999f), "coplanar triangles");
            for (int x = 0; x < 12; x++)
                for (int z = 0; z < 12; z++)
                    for (int k = 0; k < 9; k++)
                    {
                        var p = surface.Point(x, z, k);
                        Check(surface.Node(x, z, k).Relative <= 2, "relative elevation");
                        Check(p.Y == 12 + (dx * (p.X - 6) + dz * (p.Z - 6)) / 2, "absolute plane");
                    }
        }
    }

    public static void Run(TileVolume volume, TileMesher mesh, Node3D terrain)
    {
        var s = volume.Settings;
        var repeat = new TileMesher(new(s));
        Check(mesh.Grass.Points.SequenceEqual(repeat.Grass.Points) &&
              mesh.Dirt.Points.SequenceEqual(repeat.Dirt.Points), "repeat geometry");
        Check(mesh.Dirt.Points.Count > 0, "default cliffs");
        Verify(mesh, s);
        Compare(terrain, mesh.Grass, 0, "72964E");
        Compare(terrain, mesh.Dirt, 1, "896747");

        var smooth = new TileMesher(new(s with { Cragginess = 0 }));
        var rough = new TileMesher(new(s with { Cragginess = 100 }));
        Check(rough.Dirt.Points.Count > smooth.Dirt.Points.Count, "cragginess");
        Verify(rough, s);
        var flat = new TileMesher(new(s with { Variation = 0 }));
        Check(flat.Dirt.Points.Count == 0 && flat.Grass.Points.All(p => p.Y == 0), "flat");
        var small = new TileMesher(new(s with { Scale = 4 }));
        Check(!small.Grass.Points.SequenceEqual(mesh.Grass.Points), "scale");
        Verify(small, s);
        var other = new TileMesher(new(s with { Seed = -5 }));
        Check(!other.Grass.Points.SequenceEqual(mesh.Grass.Points), "seed");
        try { new TileSettings(160, 160, 48).Validate(); throw new Exception("oversize accepted"); }
        catch (ArgumentOutOfRangeException) { }
    }

    static void Compare(Node3D root, Surface s, int index, string color)
    {
        var renderer = root.GetChild<MeshInstance3D>(index);
        Check(((StandardMaterial3D)renderer.MaterialOverride).AlbedoColor.ToHtml(false) == color.ToLowerInvariant(), "material");
        var shape = root.GetChild<StaticBody3D>(index + 2).GetChild<CollisionShape3D>(0);
        var faces = ((ConcavePolygonShape3D)shape.Shape).GetFaces();
        Check(faces.SequenceEqual(s.Indices.Select(i => Presenter.Convert(s.Points[i]))), "collision faces");
    }

    static void Verify(TileMesher mesh, TileSettings s)
    {
        var edges = new HashSet<(V, V)>();
        foreach (var surface in new[] { mesh.Grass, mesh.Dirt })
            for (int i = 0; i < surface.Indices.Count; i += 3)
            {
                V a = surface.Points[i], b = surface.Points[i + 1], c = surface.Points[i + 2];
                var n = V.Normalize(V.Cross(c - a, b - a));
                Check(V.Dot(n, surface.Normals[i]) > 0.9999f, "winding");
                Check(surface == mesh.Grass ? n.Y > 0 : n.Y == 0, "face type");
                Check(a.Y >= 0 && a.Y <= s.Variation * 0.5f, "relief bound");
                Edge(a, b); Edge(b, c); Edge(c, a);
            }
        foreach (var (a, b) in edges)
            Check((a.X == b.X && (a.X == 0 || a.X == s.Width)) ||
                  (a.Z == b.Z && (a.Z == 0 || a.Z == s.Depth)), "interior seam");
        void Edge(V a, V b)
        {
            if (!edges.Remove((b, a))) Check(edges.Add((a, b)), "duplicate edge");
        }
    }
}
