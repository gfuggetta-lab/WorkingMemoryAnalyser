using Godot;

public sealed class ApplicationSettings
{
    public const string FilePath = "user://settings.cfg";

    public bool ShowDisplayInfo { get; set; } = true;
    public bool ShowSectionInfo { get; set; } = true;

    public void Load()
    {
        ShowDisplayInfo = true;
        ShowSectionInfo = true;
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
    }

    public Error Save()
    {
        using var config = new ConfigFile();
        config.SetValue("display", "show_display_info", ShowDisplayInfo);
        config.SetValue("display", "show_section_info", ShowSectionInfo);
        return config.Save(FilePath);
    }

    private static bool ReadBool(ConfigFile config, string key)
    {
        Variant value = config.GetValue("display", key, true);
        return value.VariantType == Variant.Type.Bool ? value.AsBool() : true;
    }
}
