using Godot;
using TradeJackal.Spatial;

namespace TradeJackal.Terrain;

public static class Presenter
{
    public static Vector3 Convert(System.Numerics.Vector3 p) => new(p.X, p.Y, p.Z);

    public static MeshInstance3D Create(Surface s, Vector3 phase, ShaderMaterial material)
    {
        var instance = Create(s, material);
        instance.SetInstanceShaderParameter("phase", phase);
        return instance;
    }

    public static MeshInstance3D Create(Surface s, Material material)
    {
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = s.Points.ConvertAll(Convert).ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = s.Normals.ConvertAll(Convert).ToArray();
        arrays[(int)Mesh.ArrayType.Index] = s.Indices.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return new MeshInstance3D { Mesh = mesh, MaterialOverride = material };
    }

    public static MeshInstance3D Bounds(int size)
    {
        var mesh = new ImmediateMesh();
        mesh.SurfaceBegin(Mesh.PrimitiveType.Lines, new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor = Colors.Orange,
            NoDepthTest = true
        });
        for (int i = 0; i < 8; i++)
            for (int bit = 1; bit <= 4; bit *= 2)
            {
                if ((i & bit) != 0) continue;
                static Vector3 Corner(int j) => new(j & 1, (j >> 1) & 1, (j >> 2) & 1);
                mesh.SurfaceAddVertex(Corner(i) * size);
                mesh.SurfaceAddVertex(Corner(i | bit) * size);
            }
        mesh.SurfaceEnd();
        return new() { Mesh = mesh };
    }
}
