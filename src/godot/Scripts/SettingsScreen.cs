using Godot;
using System;
using System.IO.Ports;

public partial class SettingsScreen : Control
{
    public Action ReturnToPreviousScreen { get; set; }

    [Export] public CheckBox DisplayInfoCheckBox { get; set; }
    [Export] public CheckBox SectionInfoCheckBox { get; set; }
    [Export] public OptionButton SerialPortOption { get; set; }
    [Export] public SpinBox TriggerDurationInput { get; set; }
    [Export] public SpinBox TriggerSizeInput { get; set; }
    [Export] public SpinBox PreparationTimeInput { get; set; }
    [Export] public SpinBox OffsetTimeMarkerInput { get; set; }
    [Export] public Label SaveErrorLabel { get; set; }

    public override void _Ready()
    {
        DisplayInfoCheckBox.SetPressedNoSignal(ExperimentShared.Settings.ShowDisplayInfo);
        SectionInfoCheckBox.SetPressedNoSignal(ExperimentShared.Settings.ShowSectionInfo);
        TriggerDurationInput.SetValueNoSignal(ExperimentShared.Settings.TriggerDurationMs);
        TriggerSizeInput.SetValueNoSignal(ExperimentShared.Settings.TriggerSizeCm);
        PreparationTimeInput.SetValueNoSignal(ExperimentShared.Settings.PreparationTimeMs);
        OffsetTimeMarkerInput.SetValueNoSignal(ExperimentShared.Settings.OffsetTimeMarker);
        PopulateSerialPorts();
        DisplayInfoCheckBox.GrabFocus();
    }

    private void PopulateSerialPorts()
    {
        string selectedPort = ExperimentShared.Settings.NotificationSerialPort;
        SerialPortOption.Clear();
        SerialPortOption.AddItem("None");
        SerialPortOption.SetItemMetadata(0, "");
        SerialPortOption.AddItem("Virtual");
        SerialPortOption.SetItemMetadata(-1, "Virtual");
        int selectedIndex = 0;
        bool found = false;
        if (string.Compare(selectedPort, "virtual", true) == 0)
        {
            found = true;
            selectedIndex = 1;
        }


        try
        {
            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports, StringComparer.OrdinalIgnoreCase);
            foreach (string port in ports)
            {
                int index = SerialPortOption.ItemCount;
                SerialPortOption.AddItem(port);
                SerialPortOption.SetItemMetadata(index, port);
                if (string.Equals(port, selectedPort, StringComparison.OrdinalIgnoreCase))
                {
                    selectedIndex = index;
                    found = true;
                }
            }
        }
        catch (Exception exception)
        {
            GD.PushWarning($"Unable to enumerate serial ports: {exception.Message}");
        }

        if (!string.IsNullOrEmpty(selectedPort) && (!found))
        {
            selectedIndex = SerialPortOption.ItemCount;
            SerialPortOption.AddItem($"{selectedPort} (unavailable)");
            SerialPortOption.SetItemMetadata(selectedIndex, selectedPort);
        }
        SerialPortOption.Select(selectedIndex);
    }

    private void OnSerialPortSelected(long index)
    {
        ExperimentShared.Settings.NotificationSerialPort = SerialPortOption.GetItemMetadata((int)index).AsString();
        SaveSettings();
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

    private void OnTriggerDurationChanged(double value)
    {
        ExperimentShared.Settings.TriggerDurationMs = (int)value;
        SaveSettings();
    }

    private void OnTriggerSizeChanged(double value)
    {
        ExperimentShared.Settings.TriggerSizeCm = value;
        SaveSettings();
    }

    private void OnPreparationTimeChanged(double value)
    {
        ExperimentShared.Settings.PreparationTimeMs = (int)value;
        SaveSettings();
    }

    private void OnOffsetTimeMarkerChanged(double value)
    {
        ExperimentShared.Settings.OffsetTimeMarker = (int)value;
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
        TriggerDurationInput.Apply();
        TriggerSizeInput.Apply();
        PreparationTimeInput.Apply();
        OffsetTimeMarkerInput.Apply();

        if (ReturnToPreviousScreen != null)
        {
            ReturnToPreviousScreen();
            QueueFree();
            return;
        }

        GetTree().Quit();
    }
}
