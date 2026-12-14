using Godot;
using System;

public partial class SettingsScreen : Control
{
    public Action ReturnToPreviousScreen { get; set; }

    [Export] public CheckBox DisplayInfoCheckBox { get; set; }
    [Export] public CheckBox SectionInfoCheckBox { get; set; }
    [Export] public Label SaveErrorLabel { get; set; }

    public override void _Ready()
    {
        DisplayInfoCheckBox.SetPressedNoSignal(ExperimentShared.Settings.ShowDisplayInfo);
        SectionInfoCheckBox.SetPressedNoSignal(ExperimentShared.Settings.ShowSectionInfo);
        DisplayInfoCheckBox.GrabFocus();
    }

    private void OnDisplayInfoToggled(bool enabled)
    {
        ExperimentShared.Settings.ShowDisplayInfo = enabled;
        SaveSettings();
    }

    private void OnSectionInfoToggled(bool enabled)
    {
        ExperimentShared.Settings.ShowSectionInfo = enabled;
        SaveSettings();
    }

    private void SaveSettings()
    {
        Error error = ExperimentShared.Settings.Save();
        SaveErrorLabel.Text = error == Error.Ok ? "" : $"Could not save settings: {error}";
        SaveErrorLabel.Visible = error != Error.Ok;
        if (error != Error.Ok) GD.PushError(SaveErrorLabel.Text);
    }

    private void OnClosePressed()
    {
        if (ReturnToPreviousScreen != null)
        {
            ReturnToPreviousScreen();
            QueueFree();
            return;
        }

        GetTree().Quit();
    }
}
