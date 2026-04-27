using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumCsharpBasics.Infrastructure;

namespace SeleniumCsharpBasics.Pages;

public sealed class FormPage
{
    private readonly IWebDriver _driver;

    private readonly By _usernameBy = By.Id("username");
    private readonly By _emailBy = By.Id("email");
    private readonly By _passwordBy = By.Id("password");
    private readonly By _countrySelectBy = By.Id("country");
    private readonly By _agreeTermsBy = By.Id("agreeTerms");
    private readonly By _submitButtonBy = By.Id("btnRegister");
    private readonly By _messageBy = By.Id("registerMessage");

    public FormPage(IWebDriver driver) => _driver = driver;

    public void FillBasicInfo(string username, string email, string password)
    {
        var userEl = WaitHelper.WaitVisible(_driver, _usernameBy);
        userEl.Clear();
        userEl.SendKeys(username);

        var emailEl = WaitHelper.WaitVisible(_driver, _emailBy);
        emailEl.Clear();
        emailEl.SendKeys(email);

        var passEl = WaitHelper.WaitVisible(_driver, _passwordBy);
        passEl.Clear();
        passEl.SendKeys(password);
    }

    public void SelectCountry(string countryValue)
    {
        var countryEl = WaitHelper.WaitVisible(_driver, _countrySelectBy);
        var select = new SelectElement(countryEl);
        select.SelectByValue(countryValue);
    }

    public void AcceptTerms()
    {
        var checkEl = WaitHelper.WaitVisible(_driver, _agreeTermsBy);
        if (!checkEl.Selected)
        {
            checkEl.Click();
        }
    }

    public void Submit()
    {
        var btn = WaitHelper.WaitClickable(_driver, _submitButtonBy);
        btn.Click();
    }

    public string GetResultMessage(int timeoutSeconds = 10)
    {
        var msgEl = WaitHelper.WaitVisible(_driver, _messageBy, timeoutSeconds);
        return msgEl.Text.Trim();
    }
}
