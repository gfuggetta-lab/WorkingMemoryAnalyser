using godot.Scripts;
using Godot;
using LufaUSB;
using Microsoft.Extensions.Logging;
using System;
using WMAData;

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

    public static IAsyncExperimentNotifier notifier = null;

    private static ILogger logger;

    private static void logToLogger(string msg)
    {
        logger.LogInformation(msg);
    }

    private class WithGodotLogger : ILogger
    {
        private ILogger dst;
        public WithGodotLogger(ILogger dst)
        {
            this.dst = dst;
        }
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            GD.Print(formatter(state, exception));
            dst.Log(logLevel, eventId, state, exception, formatter);
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return dst.IsEnabled(logLevel);
        }
        public IDisposable? BeginScope<TState>(TState state) 
        {
            return dst.BeginScope(state);
        }
    }



    public override void _EnterTree()
    {
        Settings.Load();
        AppLogging.Configure(ProjectSettings.GlobalizePath("user://logs"));
        logger = AppLogging.CreateLogger("wma");

        if (OS.HasFeature("editor"))
            logger = new WithGodotLogger(logger);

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

    public static IAsyncExperimentNotifier PrepareNotifier()
    {
        string port = ExperimentShared.Settings.NotificationSerialPort;
        if (string.Compare(port, "virtual", true) == 0)
        {
            return new NothingNotifier { WantUI = true };
        }
        if (string.IsNullOrWhiteSpace(port))
        {
            return new NothingNotifier();
        }

        try
        {
            var l = new LufaNotifier(port);
            l.Logger = (string msg) =>
            {
                logToLogger($"Lufa: {msg}");
            };
            return l;
        }
        catch (Exception x)
        {
            logToLogger("failed to create a USB notifier");
            logToLogger(x.Message);
            return null; // new NothingNotifier();
        }
    }

}
