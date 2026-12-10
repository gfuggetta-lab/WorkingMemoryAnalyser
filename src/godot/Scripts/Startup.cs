using Godot;
using System;

public partial class Startup : Node
{
    public override void _Ready()
    {
        Callable.From(OpenInitialScene).CallDeferred();
    }

    private void OpenInitialScene()
    {
        bool configure = Array.IndexOf(OS.GetCmdlineArgs(), "--config") >= 0
            || Array.IndexOf(OS.GetCmdlineUserArgs(), "--config") >= 0;
        string scene = configure ? "res://uiSettings.tscn" : "res://uiConsent.tscn";
        Error error = GetTree().ChangeSceneToFile(scene);
        if (error != Error.Ok)
            GD.PushError($"Could not open startup scene {scene}: {error}");
    }
}
