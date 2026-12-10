using Godot;

public partial class PlusStimulusNode : Node2D
{
    private readonly BarStimulusNode horizontalBar;
    private readonly BarStimulusNode verticalBar;

    public float LengthPx
    {
        get => horizontalBar.LengthPx;
        set
        {
            horizontalBar.LengthPx = value;
            verticalBar.WidthPx = value;
        }
    }

    public float WidthPx
    {
        get => horizontalBar.WidthPx;
        set
        {
            horizontalBar.WidthPx = value;
            verticalBar.LengthPx = value;
        }
    }

    public Color FillColor
    {
        get => horizontalBar.FillColor;
        set
        {
            horizontalBar.FillColor = value;
            verticalBar.FillColor = value;
        }
    }

    public PlusStimulusNode()
    {
        horizontalBar = new BarStimulusNode { Name = "HorizontalBar" };
        verticalBar = new BarStimulusNode { Name = "VerticalBar" };
        AddChild(horizontalBar);
        AddChild(verticalBar);
    }
}
