using Godot;
using WMAData;
using godot.Scripts;
using Microsoft.Extensions.Logging;

public partial class ExperimentShared : Node
{
    public static ApplicationSettings Settings { get; } = new ApplicationSettings();

    public static ExperimentData data = null;


    // The exam source directory where Overview.txt and Configure.txt are stored
    public static string SourcePath = "";
    // the soruce file name
    public static string SourceFileName = "";

    // The monitor selected
    public static string SelectedMonitorID = "";

    // the flag is set to true, if we pass all the screens as expected
    // the flag would be false, if launched some scene via Godot editor
    public static bool IsInitialized = false;

    private static ILogger logger;

    private static void logToLogger(string msg)
    {
        logger.LogInformation(msg);
    }

    public override void _EnterTree()
    {
        Settings.Load();
        AppLogging.Configure(ProjectSettings.GlobalizePath("user://logs"));
        logger = AppLogging.CreateLogger("wma");
        godot.WMAUtils.SetLogMethod(logToLogger);
        logger.LogInformation("----------------------------------------------------------------------");
        logger.LogInformation("Application started.");
    }

    public override void _ExitTree()
    {
        logger.LogInformation("Application stopped.");
        AppLogging.Shutdown();
    }

    public override void _Ready()
    {
        if (data == null)
            data = ExperimentData.Start();
    }
}
