using Godot;

public sealed class ApplicationSettings
{
    public const string FilePath = "user://settings.cfg";

    public bool ShowDisplayInfo { get; set; } = true;
    public bool ShowSectionInfo { get; set; } = true;
    public string NotificationSerialPort { get; set; } = string.Empty;
    public int TriggerDurationMs { get; set; } = 30;
    public double TriggerSizeCm { get; set; } = 1.0;
    public int PreparationTimeMs { get; set; } = 20;
    public int OffsetTimeMarker { get; set; } = 0;

    public void Load()
    {
        ShowDisplayInfo = true;
        ShowSectionInfo = true;
        NotificationSerialPort = string.Empty;
        TriggerDurationMs = 30;
        TriggerSizeCm = 1.0;
        PreparationTimeMs = 20;
        OffsetTimeMarker = 0;
        using var config = new ConfigFile();
        Error error = config.Load(FilePath);
        if (error == Error.FileNotFound) return;
        if (error != Error.Ok)
        {
            GD.PushWarning($"Could not load application settings: {error}");
            return;
        }

        ShowDisplayInfo = ReadBool(config, "show_display_info");
        ShowSectionInfo = ReadBool(config, "show_section_info");
        Variant port = config.GetValue("notification", "serial_port", "");
        if (port.VariantType == Variant.Type.String)
            NotificationSerialPort = port.AsString().Trim();
        double duration = ReadNumber(config, "trigger_duration_ms", 30, 1, int.MaxValue);
        TriggerDurationMs = duration == System.Math.Truncate(duration) ? (int)duration : 30;
        TriggerSizeCm = ReadNumber(config, "trigger_size_cm", 1.0, 0.01, double.MaxValue);
        double preparationTime = ReadNumber(config, "preparation_time_ms", 20, 0, int.MaxValue);
        PreparationTimeMs = preparationTime == System.Math.Truncate(preparationTime) ? (int)preparationTime : 20;
        double offsetMarker = ReadNumber(config, "offset_time_marker", 0, 0, 255);
        OffsetTimeMarker = offsetMarker == System.Math.Truncate(offsetMarker) ? (int)offsetMarker : 0;
    }

    public Error Save()
    {
        using var config = new ConfigFile();
        config.SetValue("display", "show_display_info", ShowDisplayInfo);
        config.SetValue("display", "show_section_info", ShowSectionInfo);
        config.SetValue("notification", "serial_port", NotificationSerialPort ?? string.Empty);
        config.SetValue("notification", "trigger_duration_ms", TriggerDurationMs);
        config.SetValue("notification", "trigger_size_cm", TriggerSizeCm);
        config.SetValue("notification", "preparation_time_ms", PreparationTimeMs);
        config.SetValue("notification", "offset_time_marker", OffsetTimeMarker);
        return config.Save(FilePath);
    }

    private static double ReadNumber(ConfigFile config, string key, double fallback, double minimum, double maximum)
    {
        Variant value = config.GetValue("notification", key, fallback);
        if (value.VariantType != Variant.Type.Int && value.VariantType != Variant.Type.Float)
            return fallback;

        double number = value.AsDouble();
        return double.IsFinite(number) && number >= minimum && number <= maximum ? number : fallback;
    }

    private static bool ReadBool(ConfigFile config, string key)
    {
        Variant value = config.GetValue("display", key, true);
        return value.VariantType == Variant.Type.Bool ? value.AsBool() : true;
    }
}
