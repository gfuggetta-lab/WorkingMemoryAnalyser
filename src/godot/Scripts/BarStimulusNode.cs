using Godot;

public partial class BarStimulusNode : MeshInstance2D
{
    // Geometry is shared; dimensions and appearance belong to each instance.
    private static readonly QuadMesh SharedMesh = new QuadMesh { Size = Vector2.One };
    private float lengthPx;
    private float widthPx;

    public float LengthPx
    {
        get => lengthPx;
        set
        {
            lengthPx = value;
            Scale = new Vector2(lengthPx, widthPx);
        }
    }

    public float WidthPx
    {
        get => widthPx;
        set
        {
            widthPx = value;
            Scale = new Vector2(lengthPx, widthPx);
        }
    }

    public float Theta
    {
        get => Rotation;
        set => Rotation = value;
    }

    public Color FillColor
    {
        get => SelfModulate;
        set => SelfModulate = value;
    }

    public BarStimulusNode()
    {
        Mesh = SharedMesh;
        Scale = Vector2.Zero;
        FillColor = default;
    }
}
