using OpenQA.Selenium;
using SeleniumCsharpBasics.Infrastructure;

namespace SeleniumCsharpBasics.Pages;

public sealed class LoginPage
{
    private readonly IWebDriver _driver;

    private readonly By _usernameBy = By.Id("username");
    private readonly By _passwordBy = By.Id("password");
    private readonly By _loginButtonBy = By.Id("btnLogin");
    private readonly By _messageBy = By.Id("loginMessage");

    public LoginPage(IWebDriver driver) => _driver = driver;

    public void EnterUsername(string username)
    {
        var el = WaitHelper.WaitVisible(_driver, _usernameBy);
        el.Clear();
        el.SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        var el = WaitHelper.WaitVisible(_driver, _passwordBy);
        el.Clear();
        el.SendKeys(password);
    }

    public void ClickLogin()
    {
        var btn = WaitHelper.WaitClickable(_driver, _loginButtonBy);
        btn.Click();
    }

    public string GetLoginMessage(int timeoutSeconds = 10)
    {
        var el = WaitHelper.WaitVisible(_driver, _messageBy, timeoutSeconds);
        return el.Text.Trim();
    }

    public bool Login(string username, string password, out string message)
    {
        EnterUsername(username);
        EnterPassword(password);
        ClickLogin();
        message = GetLoginMessage();

        return message.Contains("thành công", StringComparison.OrdinalIgnoreCase);
    }
}
