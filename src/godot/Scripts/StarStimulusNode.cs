using Godot;
using System;

public partial class StarStimulusNode : MeshInstance2D
{
    private static readonly ArrayMesh SharedMesh = CreateStarMesh();
    private float outerRadiusPx;

    public float OuterRadiusPx
    {
        get => outerRadiusPx;
        set
        {
            outerRadiusPx = value;
            Scale = new Vector2(value, value);
        }
    }

    public Color FillColor
    {
        get => SelfModulate;
        set => SelfModulate = value;
    }

    public StarStimulusNode()
    {
        Mesh = SharedMesh;
        Scale = Vector2.Zero;
        FillColor = default;
    }

    private static ArrayMesh CreateStarMesh()
    {
        // Center followed by the five outer points; preserve the original triangle order.
        var vertices = new Vector3[6];
        for (int i = 0; i < 5; i++)
        {
            float theta = (MathF.PI * 2.0f / 5) * i;
            vertices[i + 1] = new Vector3(MathF.Sin(theta), -MathF.Cos(theta), 0);
        }

        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Godot.Mesh.ArrayType.Max);
        arrays[(int)Godot.Mesh.ArrayType.Vertex] = vertices;
        arrays[(int)Godot.Mesh.ArrayType.Index] = new int[]
        {
            0, 3, 1,
            0, 1, 4,
            0, 2, 5,
            0, 5, 3,
            0, 4, 2
        };

        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}
