using OpenQA.Selenium;

namespace SeleniumCsharpBasics.Utils;

public static class ScreenshotHelper
{
    public static string Save(IWebDriver driver, string prefix = "error")
    {
        if (driver is not ITakesScreenshot takesScreenshot)
            return string.Empty;

        Directory.CreateDirectory("screenshots");

        var fileName = $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        var path = Path.Combine("screenshots", fileName);

        var screenshot = takesScreenshot.GetScreenshot();
        screenshot.SaveAsFile(path);

        return path;
    }
}
