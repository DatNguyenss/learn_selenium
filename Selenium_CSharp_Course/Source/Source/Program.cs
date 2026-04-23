using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class RegisterFormExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/register-demo");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // Username
                IWebElement username = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                username.Clear();
                username.SendKeys("new_user_123");

                // Email
                IWebElement email = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("email"))
                );
                email.Clear();
                email.SendKeys("new_user_123@example.com");

                // Password
                IWebElement password = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                password.Clear();
                password.SendKeys("P@ssw0rd!");

                // Country dropdown
                IWebElement countrySelectElement = wait.Until(
                    drv => drv.FindElement(By.Id("country"))
                );
                var countrySelect = new SelectElement(countrySelectElement);
                countrySelect.SelectByValue("vn");

                // Checkbox agree terms
                IWebElement agreeCheckbox = wait.Until(
                    drv => drv.FindElement(By.Id("agreeTerms"))
                );
                if (!agreeCheckbox.Selected)
                {
                    agreeCheckbox.Click();
                }

                // Click Register
                IWebElement registerButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnRegister"))
                );
                registerButton.Click();

                // Chờ message kết quả
                IWebElement message = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("registerMessage"))
                );

                Console.WriteLine("Kết quả đăng ký: " + message.Text);
                Console.ReadLine();
            }
            finally
            {
                driver?.Quit();
            }
        }
    }
}
