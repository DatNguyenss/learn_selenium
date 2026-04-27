using SeleniumCsharpBasics.Config;
using SeleniumCsharpBasics.Infrastructure;
using SeleniumCsharpBasics.Pages;
using SeleniumCsharpBasics.Utils;

namespace SeleniumCsharpBasics;

internal static class Program
{
    private static void Main(string[] args)
    {
        SimpleConfig.Load("config.txt");

        var baseUrl = SimpleConfig.Get("BASE_URL", "https://example.com");
        var loginUrl = $"{baseUrl.TrimEnd('/')}/login-demo";
        var registerUrl = $"{baseUrl.TrimEnd('/')}/register-demo";

        var username = SimpleConfig.Get("USERNAME", "testuser");
        var password = SimpleConfig.Get("PASSWORD", "123456");

        var headless = SimpleConfig.GetBool("HEADLESS", false);
        var maxLoginRetry = SimpleConfig.GetInt("MAX_LOGIN_RETRY", 2);

        using var browser = new BrowserManager(headless: headless);

        try
        {
            Logger.Info("===== BƯỚC 1: LOGIN =====");

            var loggedIn = false;
            var loginMessage = string.Empty;

            for (var attempt = 1; attempt <= maxLoginRetry && !loggedIn; attempt++)
            {
                Logger.Info($"[LOGIN] Thử lần {attempt}/{maxLoginRetry}");

                browser.OpenUrl(loginUrl);
                var loginPage = new LoginPage(browser.Driver);
                loggedIn = loginPage.Login(username, password, out loginMessage);

                Logger.Info($"[LOGIN] Kết quả: {loginMessage}");

                if (!loggedIn)
                {
                    if (loginMessage.Contains("Sai mật khẩu", StringComparison.OrdinalIgnoreCase))
                    {
                        Logger.Warn("[LOGIN] Sai mật khẩu, dừng retry.");
                        break;
                    }

                    Thread.Sleep(2000);
                }
            }

            if (!loggedIn)
            {
                Logger.Error("Không thể đăng nhập, kết thúc tool.");
                return;
            }

            Logger.Info("===== BƯỚC 2: ĐIỀN FORM =====");

            browser.OpenUrl(registerUrl);
            var formPage = new FormPage(browser.Driver);

            formPage.FillBasicInfo("new_user_123", "new_user_123@example.com", "P@ssw0rd!");
            formPage.SelectCountry("vn");
            formPage.AcceptTerms();
            formPage.Submit();

            var formMessage = formPage.GetResultMessage();
            Logger.Info("Kết quả điền form: " + formMessage);
        }
        catch (Exception ex)
        {
            Logger.Error("Có lỗi xảy ra: " + ex);
            var ss = ScreenshotHelper.Save(browser.Driver, "unhandled");
            if (!string.IsNullOrWhiteSpace(ss))
                Logger.Info("Đã chụp screenshot: " + ss);
        }
        finally
        {
            Logger.Info("Tool chạy xong.");
        }
    }
}
