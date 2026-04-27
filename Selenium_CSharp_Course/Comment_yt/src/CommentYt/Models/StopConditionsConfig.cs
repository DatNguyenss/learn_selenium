namespace CommentYt.Models;

internal sealed class StopConditionsConfig
{
    public bool StopOnCaptchaOrVerify { get; set; } = true;
    public bool StopIfNotLoggedIn { get; set; } = true;
    public bool StopIfRestrictedOrBlocked { get; set; } = true;
}

