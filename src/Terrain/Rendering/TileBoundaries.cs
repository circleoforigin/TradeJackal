using Godot;
using System.Collections.Generic;

namespace TradeJackal.Terrain;

public static class TileBoundaries
{
    // Outline intersections with the block planes, excluding prism diagonals.
    public static MeshInstance3D Create(bool planar, params Surface[] surfaces)
    {
        var vertices = new List<Vector3>();
        foreach (var surface in surfaces)
            for (int i = 0; i < surface.Indices.Count; i++)
            {
                var a = Presenter.Convert(surface.Points[surface.Indices[i]]);
                var b = Presenter.Convert(surface.Points[surface.Indices[i % 3 == 2 ? i - 2 : i + 1]]);
                if ((a.X == b.X && a.X == Mathf.Floor(a.X)) ||
                    (a.Z == b.Z && a.Z == Mathf.Floor(a.Z)) ||
                    (!planar && a.Y == b.Y && a.Y * 4 % 2 != 0))
                {
                    vertices.Add(a);
                    vertices.Add(b);
                }
            }
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Lines, arrays);
        return new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                AlbedoColor = new Color("f7e3a2")
            },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
        };
    }
}
