namespace SeleniumCsharpBasics.Config;

public static class SimpleConfig
{
    private static readonly Dictionary<string, string> Settings = new(StringComparer.OrdinalIgnoreCase);

    public static void Load(string path = "config.txt")
    {
        Settings.Clear();

        if (!File.Exists(path))
            return;

        var lines = File.ReadAllLines(path);
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            var parts = line.Split('=', 2);
            if (parts.Length == 2)
            {
                Settings[parts[0].Trim()] = parts[1].Trim();
            }
        }
    }

    public static string Get(string key, string defaultValue = "")
        => Settings.TryGetValue(key, out var value) ? value : defaultValue;

    public static int GetInt(string key, int defaultValue)
        => int.TryParse(Get(key), out var v) ? v : defaultValue;

    public static bool GetBool(string key, bool defaultValue)
        => bool.TryParse(Get(key), out var v) ? v : defaultValue;
}
