using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics.Infrastructure;

public sealed class BrowserManager : IDisposable
{
    public IWebDriver Driver { get; }

    public BrowserManager(bool headless = false)
    {
        var options = new ChromeOptions();

        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }

        Driver = new ChromeDriver(options);
        Driver.Manage().Window.Maximize();
    }

    public void OpenUrl(string url) => Driver.Navigate().GoToUrl(url);

    public void Dispose()
    {
        try
        {
            Driver.Quit();
        }
        catch
        {
            // ignore cleanup errors
        }
    }
}
