using Godot;

namespace TradeJackal.Terrain;

public static class Collider
{
    public static StaticBody3D Create(Surface surface)
    {
        var faces = new Vector3[surface.Indices.Count];
        for (int i = 0; i < faces.Length; i++)
        {
            var p = surface.Points[surface.Indices[i]];
            faces[i] = new(p.X, p.Y, p.Z);
        }
        var shape = new ConcavePolygonShape3D();
        shape.SetFaces(faces);
        var body = new StaticBody3D();
        body.AddChild(new CollisionShape3D { Shape = shape });
        return body;
    }
}
