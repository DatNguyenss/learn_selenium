namespace SeleniumCsharpBasics.Utils;

public static class Logger
{
    private static readonly object LockObj = new();

    public static void Info(string message) => Write("INFO", message);
    public static void Warn(string message) => Write("WARN", message);
    public static void Error(string message) => Write("ERROR", message);

    public static void Write(string level, string message)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

        lock (LockObj)
        {
            Console.WriteLine(line);
            Directory.CreateDirectory("logs");
            File.AppendAllText(Path.Combine("logs", "tool.log"), line + Environment.NewLine);
        }
    }
}
