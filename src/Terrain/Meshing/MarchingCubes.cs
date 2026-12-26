using System;
using System.Collections.Generic;
using System.Numerics;
using TradeJackal.Spatial;

namespace TradeJackal.Terrain;

public sealed class Surface
{
    public readonly List<Vector3> Points = new();
    public readonly List<Vector3> Normals = new();
    public readonly List<int> Indices = new();
    public long Bytes => 24L * Points.Count + 4L * Indices.Count;
}

// Construct the Marching Cubes polygons from face crossings instead of a case table.
public sealed class MarchingCubes(Func<Address, float> sample, Address origin, int resolution)
{
    static readonly Address[] Corners = [
        new(0,0,0),new(1,0,0),new(1,1,0),new(0,1,0),
        new(0,0,1),new(1,0,1),new(1,1,1),new(0,1,1)];
    static readonly (int A, int B)[] Edges = [
        (0,1),(1,2),(3,2),(0,3),(4,5),(5,6),(7,6),(4,7),(0,4),(1,5),(2,6),(3,7)];
    // Opposite faces use identical traversal in global axes.
    static readonly int[][] Faces = [
        [0,1,2,3],[4,5,6,7],[0,9,4,8],[2,10,6,11],[3,11,7,8],[1,10,5,9]];
    readonly Dictionary<(Address, Address), int> cache = new();
    readonly int[] first = new int[12], second = new int[12], ids = new int[12];
    readonly float[] values = new float[8];
    public Surface Mesh { get; } = new();

    Vector3 Outward(Address p) => new(
        sample(p + new Address(-1, 0, 0)) - sample(p + new Address(1, 0, 0)),
        sample(p + new Address(0, -1, 0)) - sample(p + new Address(0, 1, 0)),
        sample(p + new Address(0, 0, -1)) - sample(p + new Address(0, 0, 1)));

    int Vertex(Address a, Address b, float da, float db)
    {
        var key = da == 0 ? (a, a) : db == 0 ? (b, b) : (a, b);
        if (cache.TryGetValue(key, out int id)) return id;
        float t = da / (da - db);
        Vector3 start = new(a.X - origin.X, a.Y - origin.Y, a.Z - origin.Z);
        Vector3 delta = new(b.X - a.X, b.Y - a.Y, b.Z - a.Z);
        var normal = Vector3.Lerp(Outward(a), Outward(b), t);
        id = Mesh.Points.Count;
        Mesh.Points.Add((start + t * delta) / resolution);
        Mesh.Normals.Add(normal.LengthSquared() > 0 ? Vector3.Normalize(normal) : Vector3.UnitY);
        return cache[key] = id;
    }

    void Link(int a, int b)
    {
        if (first[a] < 0) first[a] = b;
        else second[a] = b;
        if (first[b] < 0) first[b] = a;
        else second[b] = a;
    }

    void Triangle(int a, int b, int c)
    {
        var cross = Vector3.Cross(Mesh.Points[b] - Mesh.Points[a], Mesh.Points[c] - Mesh.Points[a]);
        if (cross.LengthSquared() == 0) return;
        // Godot front faces wind clockwise.
        if (Vector3.Dot(cross, Mesh.Normals[a] + Mesh.Normals[b] + Mesh.Normals[c]) > 0)
            (b, c) = (c, b);
        Mesh.Indices.Add(a);
        Mesh.Indices.Add(b);
        Mesh.Indices.Add(c);
    }

    public void Cell(Address p)
    {
        int solid = 0;
        for (int i = 0; i < 8; i++)
            if ((values[i] = sample(p + Corners[i])) > 0) solid++;
        if (solid is 0 or 8) return;

        Array.Fill(first, -1);
        for (int i = 0; i < 12; i++)
        {
            var (a, b) = Edges[i];
            ids[i] = (values[a] > 0) == (values[b] > 0) ? -1 :
                Vertex(p + Corners[a], p + Corners[b], values[a], values[b]);
        }

        Span<int> hits = stackalloc int[4];
        foreach (var face in Faces)
        {
            int n = 0;
            foreach (int e in face) if (ids[e] >= 0) hits[n++] = e;
            if (n == 2) Link(hits[0], hits[1]);
            if (n != 4) continue;
            var (a, b) = Edges[face[0]];
            var (d, c) = Edges[face[2]];
            int shift = (double)values[a] * values[c] >= (double)values[b] * values[d] ? 0 : 1;
            Link(face[shift], face[shift + 1]);
            Link(face[shift + 2], face[(shift + 3) % 4]);
        }

        for (int i = 0; i < 12; i++)
        {
            if (first[i] < 0) continue;
            int prev = i, current = first[i];
            first[i] = -1;
            while (current != i)
            {
                int next = first[current] == prev ? second[current] : first[current];
                if (next != i) Triangle(ids[i], ids[current], ids[next]);
                first[current] = -1;
                prev = current;
                current = next;
            }
        }
    }
}
