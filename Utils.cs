namespace ReproApp;

public static class Utils
{
    private const string Tag = "ReproApp";

    public static void Log(string message)
    {
        System.Diagnostics.Debug.WriteLine($"[{Tag}] {message}");

#if ANDROID
        Android.Util.Log.Info(Tag, message);
#elif IOS
        CoreFoundation.OSLog.Default.Log(CoreFoundation.OSLogLevel.Info, $"[{Tag}] {message}");
#endif
    }
}
