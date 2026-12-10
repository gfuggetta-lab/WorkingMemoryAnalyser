using Godot;
using System;

// Circle based geomtry.
// It's drive by the numer of the sides that needs to be drawn
// i.e. 3 gives triangle, 6 gives hex, etc
// Regular polygons and polygonal rings, with a private mesh per instance.
public partial class RegularShapeStimulusNode : MeshInstance2D
{
    private readonly ArrayMesh shapeMesh = new ArrayMesh();
    private float outerRadiusPx;
    private float lineWidthPx;
    private int pointCount;
    private bool filled;
    private bool meshDirty = true;

    public float OuterRadiusPx
    {
        get => outerRadiusPx;
        set
        {
            if (outerRadiusPx == value) return;
            outerRadiusPx = value;
            Scale = Vector2.One * Math.Max(0.0f, value);
            UpdateGeometry();
        }
    }

    public float LineWidthPx
    {
        get => lineWidthPx;
        set
        {
            if (lineWidthPx == value) return;
            lineWidthPx = value;
            UpdateGeometry();
        }
    }

    public int PointCount
    {
        get => pointCount;
        set
        {
            if (pointCount == value) return;
            pointCount = value;
            UpdateGeometry();
        }
    }

    public bool Filled
    {
        get => filled;
        set
        {
            if (filled == value) return;
            filled = value;
            UpdateGeometry();
        }
    }

    public float RotationRadians
    {
        get => Rotation;
        set => Rotation = value;
    }

    public Color FillColor
    {
        get => SelfModulate;
        set => SelfModulate = value;
    }

    public RegularShapeStimulusNode()
    {
        Mesh = shapeMesh;
        Scale = Vector2.Zero;
        FillColor = default;
    }

    public override void _EnterTree()
    {
        if (meshDirty) RebuildMesh();
    }

    private void UpdateGeometry()
    {
        meshDirty = true;
        // Object initializers are applied before entering the tree; build only once then.
        if (IsInsideTree()) RebuildMesh();
    }

    private void RebuildMesh()
    {
        shapeMesh.ClearSurfaces();
        meshDirty = false;
        if (pointCount < 3 || outerRadiusPx <= 0.0f) return;

        float innerRadius = Math.Max(0.0f, outerRadiusPx - lineWidthPx) / outerRadiusPx;
        bool solid = filled || innerRadius == 0.0f;
        if (!solid && innerRadius == 1.0f) return;

        var vertices = new Vector3[solid ? pointCount + 1 : pointCount * 2];
        var indices = new int[pointCount * (solid ? 3 : 6)];
        for (int i = 0; i < pointCount; i++)
        {
            float theta = (MathF.PI * 2.0f / pointCount) * i;
            vertices[i] = new Vector3(MathF.Sin(theta), MathF.Cos(theta), 0);
            if (!solid) vertices[pointCount + i] = vertices[i] * innerRadius;

            int next = (i + 1) % pointCount;
            int offset = i * (solid ? 3 : 6);
            indices[offset] = i;
            indices[offset + 1] = pointCount + (solid ? 0 : i);
            indices[offset + 2] = solid ? next : pointCount + next;
            if (!solid)
            {
                indices[offset + 3] = i;
                indices[offset + 4] = pointCount + next;
                indices[offset + 5] = next;
            }
        }

        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Godot.Mesh.ArrayType.Max);
        arrays[(int)Godot.Mesh.ArrayType.Vertex] = vertices;
        arrays[(int)Godot.Mesh.ArrayType.Index] = indices;
        shapeMesh.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles, arrays);
    }
}
