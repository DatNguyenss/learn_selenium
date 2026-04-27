// Model cấu hình đọc từ `appsettings.json`.
// TODO:
// - Map đầy đủ các field theo spec (videoUrl, browser, headless, profileMode, ...).
// - Validate: delaySecondsMin <= delaySecondsMax, maxCommentsPerRun > 0, videoUrl not null.
// - Có thể thêm method Validate() trả list lỗi để fail-fast.

namespace CommentYt.Models;

internal sealed class AppConfig
{
    public string VideoUrl { get; set; } = "";
    public string Browser { get; set; } = "chrome"; // "chrome" | "edge"
    public bool Headless { get; set; }

    public string ProfileMode { get; set; } = "chromeProfile"; // "chromeProfile" | "cookies"
    public string? ChromeUserDataDir { get; set; }
    public string? ProfileDirectory { get; set; }
    public string? CookieFilePath { get; set; }

    public string CommentsSourcePath { get; set; } = "input\\comments.txt";
    public string PostStrategy { get; set; } = "sequential"; // "sequential" | "random"
    public int MaxCommentsPerRun { get; set; } = 1;

    public int DelaySecondsMin { get; set; } = 5;
    public int DelaySecondsMax { get; set; } = 10;

    public TimeoutsConfig Timeouts { get; set; } = new();
    public StopConditionsConfig StopConditions { get; set; } = new();

    public bool DryRun { get; set; } = true;
    public string OutputDir { get; set; } = "output";
}

