using System;
using System.Numerics;

namespace TradeJackal.Terrain.Tiled;

public sealed class TileMesher
{
    public Surface Grass { get; } = new();
    public Surface Dirt { get; } = new();
    static ReadOnlySpan<int> Ring => PlanarSurface.Ring;
    static readonly Vector3 Half = new(0, 0.25f, 0);

    private TileMesher() { }

    internal static TileMesher FromPlanes(PlanarSurface map)
    {
        var mesh = new TileMesher();
        for (int x = 0; x < map.Settings.Width; x++)
            for (int z = 0; z < map.Settings.Depth; z++)
            {
                var center = map.Point(x, z, 4);
                for (int i = 0; i < 8; i++)
                {
                    int shift = map.Offset(x, z, i);
                    var lift = Vector3.UnitY * (shift * 0.5f);
                    var a = map.Point(x, z, Ring[i]) + lift;
                    var b = map.Point(x, z, Ring[i + 1]) + lift;
                    mesh.Face(center + lift, a, b);
                    mesh.Wall(center + lift, a, map.Offset(x, z, (i + 7) % 8) - shift);
                    // Own the north and west edges. The opposite sector is
                    // reversed because the neighboring ring winds the same way.
                    if (i < 2 && z > 0)
                        mesh.Wall(a, b, map.Offset(x, z - 1, 5 - i) - shift);
                    if (i >= 6 && x > 0)
                        mesh.Wall(a, b, map.Offset(x - 1, z, 9 - i) - shift);
                }
            }
        return mesh;
    }

    // Adjacent edge profiles have identical gradients. Their difference is
    // the constant shelf offset. Split at every vertical level so walls
    // meeting at a corner also share all intermediate edge vertices.
    void Wall(Vector3 a, Vector3 b, int delta)
    {
        if (delta == 0) return;
        var step = Vector3.UnitY * (delta > 0 ? 0.5f : -0.5f);
        var outward = Vector3.Cross(b - a, step);
        for (int h = 0; h < System.Math.Abs(delta); h++)
        {
            Quad(a, b, b + step, a + step, outward);
            a += step;
            b += step;
        }
    }

    public TileMesher(TileVolume volume)
    {
        var s = volume.Settings;
        for (int x = 0; x < s.Width; x++)
            for (int z = 0; z < s.Depth; z++)
                for (int y = 0; y <= s.Variation; y++)
                {
                    int mask = volume.Mask(x, y, z);
                    if (mask is 0 or 0x3ffff) continue;
                    Vector3 origin = new(x, y * 0.5f, z);
                    for (int i = 0; i < 8; i++)
                        Prism(origin, mask, 4, Ring[i], Ring[i + 1]);
                }
    }

    static int State(int mask, int i) => ((mask >> i) & 1) + ((mask >> (i + 9)) & 1);
    static Vector3 Point(Vector3 origin, int i) => origin + new Vector3(i % 3, 0, i / 3) * 0.5f;

    // Sort the three vertical edges by occupied endpoint count, 2 >= 1 >= 0.
    // A crossing is always the midpoint of a binary edge. The same rule applies
    // on all neighboring prisms, including across planes and tile boundaries.
    void Prism(Vector3 origin, int mask, int i, int j, int k)
    {
        if (State(mask, i) < State(mask, j)) (i, j) = (j, i);
        if (State(mask, j) < State(mask, k)) (j, k) = (k, j);
        if (State(mask, i) < State(mask, j)) (i, j) = (j, i);
        int code = 100 * State(mask, i) + 10 * State(mask, j) + State(mask, k);
        Vector3 a = Point(origin, i), b = Point(origin, j), c = Point(origin, k);
        Vector3 ab = (a + b) / 2, ac = (a + c) / 2, bc = (b + c) / 2;
        switch (code)
        {
            case 111: Face(a, b, c); break;
            case 211: Quad(ab + Half, ac + Half, c, b); break;
            case 221: Face(ac + Half, bc + Half, c); break;
            case 110: Quad(ac - Half, bc - Half, b, a); break;
            case 100: Face(a, ab - Half, ac - Half); break;
            case 220: Quad(ac - Half, bc - Half, bc + Half, ac + Half, c - a); break;
            case 200: Quad(ab - Half, ac - Half, ac + Half, ab + Half, c - a); break;
            case 210:
                Face(b, bc - Half, ac - Half);
                Face(b, ac - Half, ac + Half, c - a);
                Face(b, ac + Half, ab + Half);
                break;
        }
    }

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward = default)
    {
        Face(a, b, c, outward);
        Face(a, c, d, outward);
    }

    void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 outward = default)
    {
        var surface = outward == default ? Grass : Dirt;
        var normal = Vector3.Normalize(Vector3.Cross(c - a, b - a));
        if (Vector3.Dot(normal, outward == default ? Vector3.UnitY : outward) < 0)
        {
            (b, c) = (c, b);
            normal = -normal;
        }
        Add(surface, a, normal);
        Add(surface, b, normal);
        Add(surface, c, normal);
    }

    static void Add(Surface s, Vector3 p, Vector3 n)
    {
        s.Indices.Add(s.Points.Count);
        s.Points.Add(p);
        s.Normals.Add(n);
    }
}
