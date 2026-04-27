namespace CommentYt.Models;

internal sealed class TimeoutsConfig
{
    // TODO: dùng cho driver.Manage().Timeouts().PageLoad + WebDriverWait
    public int PageLoadSeconds { get; set; } = 60;
    public int ExplicitWaitSeconds { get; set; } = 15;
}

