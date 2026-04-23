## PHẦN 9 – TỔ CHỨC TOOL SELENIUM CHUYÊN NGHIỆP

Mục tiêu:

- Không viết tất cả code trong `Main`.
- Biết cách **tách hàm**:
  - `OpenBrowser()`
  - `Login()`
  - `FillForm()`
- Thiết kế **tool automation hoàn chỉnh**:
  - Có cấu hình.
  - Có retry.
  - Có xử lý lỗi (log, screenshot).

---

### 1. Tách hàm cơ bản – OpenBrowser, Login, FillForm

Ta sẽ tạo một cấu trúc đơn giản:

- Class `BrowserManager` – chịu trách nhiệm mở/đóng browser.
- Class `LoginPage` – chứa các thao tác của trang login.
- Class `FormPage` – chứa các thao tác điền form.

> Ở đây làm theo phong cách gần giống **Page Object Model** nhưng đơn giản hoá để dễ hiểu.

---

#### 1.1. Class `BrowserManager`

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics.Infrastructure
{
    public class BrowserManager : IDisposable
    {
        public IWebDriver Driver { get; private set; }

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

        public void OpenUrl(string url)
        {
            Driver.Navigate().GoToUrl(url);
        }

        public void Dispose()
        {
            try
            {
                Driver.Quit();
            }
            catch
            {
                // Ignored
            }
        }
    }
}
```

**Tư duy:**

- Đưa việc khởi tạo / huỷ driver vào 1 class riêng.
- Sử dụng `IDisposable` để có thể dùng `using` đảm bảo đóng driver.

---

#### 1.2. Class helper `WaitHelper` (dùng lại)

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics.Infrastructure
{
    public static class WaitHelper
    {
        public static IWebElement WaitVisible(IWebDriver driver, By by, int timeoutSeconds = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.ElementIsVisible(by));
        }

        public static IWebElement WaitClickable(IWebDriver driver, By by, int timeoutSeconds = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.ElementToBeClickable(by));
        }
    }
}
```

---

#### 1.3. Class `LoginPage`

```csharp
using OpenQA.Selenium;
using SeleniumCsharpBasics.Infrastructure;

namespace SeleniumCsharpBasics.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;

        // Locator
        private readonly By _usernameBy = By.Id("username");
        private readonly By _passwordBy = By.Id("password");
        private readonly By _loginButtonBy = By.Id("btnLogin");
        private readonly By _messageBy = By.Id("loginMessage");

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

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

            // logic đánh giá thành công/thất bại
            if (message.Contains("thành công", StringComparison.OrdinalIgnoreCase))
                return true;

            return false;
        }
    }
}
```

**Tư duy:**

- Mỗi page/class:
  - **Tự quản lý locator** của chính nó.
  - Expose các hàm hành vi (EnterUsername, ClickLogin, Login).
- Code bên ngoài **chỉ gọi hàm**, không phải quan tâm XPath/Id.

---

#### 1.4. Class `FormPage` (ví dụ form điền thông tin)

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumCsharpBasics.Infrastructure;

namespace SeleniumCsharpBasics.Pages
{
    public class FormPage
    {
        private readonly IWebDriver _driver;

        private readonly By _usernameBy = By.Id("username");
        private readonly By _emailBy = By.Id("email");
        private readonly By _passwordBy = By.Id("password");
        private readonly By _countrySelectBy = By.Id("country");
        private readonly By _agreeTermsBy = By.Id("agreeTerms");
        private readonly By _submitButtonBy = By.Id("btnRegister");
        private readonly By _messageBy = By.Id("registerMessage");

        public FormPage(IWebDriver driver)
        {
            _driver = driver;
        }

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
}
```

---

### 2. Viết tool automation hoàn chỉnh (phiên bản đơn giản)

Ta gom lại trong `Program.cs`:

- Đọc cấu hình (tạm hard-code).
- Mở browser.
- Gọi `LoginPage.Login`.
- Nếu thành công → sang trang form, gọi `FormPage` để điền.
- Có retry rudimentary.

```csharp
using SeleniumCsharpBasics.Infrastructure;
using SeleniumCsharpBasics.Pages;

namespace SeleniumCsharpBasics
{
    internal class AutomationTool
    {
        static void Main(string[] args)
        {
            // "Cấu hình" đơn giản (sau có thể đọc từ file/json)
            string baseUrl = "https://example.com";
            string loginUrl = $"{baseUrl}/login-demo";
            string registerUrl = $"{baseUrl}/register-demo";

            string username = "testuser";
            string password = "123456";

            // Số lần retry login nếu gặp lỗi tạm thời
            int maxLoginRetry = 2;

            using var browser = new BrowserManager(headless: false); // true nếu muốn ẩn

            try
            {
                // ====== BƯỚC 1: LOGIN ======
                int attempt = 0;
                bool loggedIn = false;
                string loginMessage = string.Empty;

                while (attempt < maxLoginRetry && !loggedIn)
                {
                    attempt++;
                    Console.WriteLine($"[LOGIN] Thử lần {attempt}/{maxLoginRetry}");

                    browser.OpenUrl(loginUrl);

                    var loginPage = new LoginPage(browser.Driver);
                    loggedIn = loginPage.Login(username, password, out loginMessage);

                    Console.WriteLine($"[LOGIN] Kết quả: {loginMessage}");

                    if (!loggedIn)
                    {
                        // Nếu lỗi không phải do mật khẩu sai mà do lỗi hệ thống tạm thời
                        // có thể kiểm tra text và quyết định retry hay dừng
                        if (loginMessage.Contains("Sai mật khẩu", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("[LOGIN] Sai mật khẩu, dừng retry.");
                            break;
                        }

                        Console.WriteLine("[LOGIN] Thử lại sau 2 giây...");
                        Thread.Sleep(2000);
                    }
                }

                if (!loggedIn)
                {
                    Console.WriteLine("Không thể đăng nhập, kết thúc tool.");
                    return;
                }

                // ====== BƯỚC 2: ĐIỀN FORM ======
                Console.WriteLine("Đăng nhập thành công. Chuyển sang trang đăng ký để demo FillForm...");

                browser.OpenUrl(registerUrl);

                var formPage = new FormPage(browser.Driver);

                formPage.FillBasicInfo("new_user_123", "new_user_123@example.com", "P@ssw0rd!");
                formPage.SelectCountry("vn");
                formPage.AcceptTerms();
                formPage.Submit();

                string formMessage = formPage.GetResultMessage();
                Console.WriteLine("Kết quả điền form: " + formMessage);

                Console.WriteLine("Tool chạy xong. Nhấn Enter để thoát.");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Có lỗi xảy ra trong tool: " + ex.Message);
                // TODO: gọi ScreenshotHelper nếu muốn
            }
        }
    }
}
```

**Điểm chính:**

- `Main` trở nên **rất gọn**:
  - Chỉ điều phối (orchestrate) các page.
- Các chi tiết (XPath, Id, Wait…) nằm trong từng class.

---

### 3. Thêm cấu hình (config) đơn giản

Thay vì hard-code:

```csharp
string baseUrl = "https://example.com";
string username = "testuser";
string password = "123456";
```

Ta có thể:

- Đọc từ file JSON.
- Đọc từ `appsettings.json`, `app.config`, hoặc file .ini tự tạo.

Ví dụ cực đơn giản: file `config.txt` với format:

```text
BASE_URL=https://example.com
USERNAME=testuser
PASSWORD=123456
```

Code đọc:

```csharp
public static class SimpleConfig
{
    private static readonly Dictionary<string, string> _settings = new();

    static SimpleConfig()
    {
        var lines = File.ReadAllLines("config.txt");
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                continue;

            var parts = line.Split('=', 2);
            if (parts.Length == 2)
            {
                _settings[parts[0].Trim()] = parts[1].Trim();
            }
        }
    }

    public static string Get(string key, string defaultValue = "")
    {
        return _settings.TryGetValue(key, out var value) ? value : defaultValue;
    }
}
```

Sử dụng:

```csharp
string baseUrl = SimpleConfig.Get("BASE_URL");
string username = SimpleConfig.Get("USERNAME");
string password = SimpleConfig.Get("PASSWORD");
```

**Tại sao cần config?**

- Để:
  - Đổi URL, account, mode headless mà **không cần sửa code**.
  - Chạy nhiều môi trường (dev/test/prod).

---

### 4. Thêm retry & xử lý lỗi

Trong ví dụ ở trên, ta đã có:

- Vòng while retry login khi gặp lỗi tạm thời.
- Check message để quyết định tiếp tục hay dừng.

Có thể nâng cấp:

- Cho từng bước (login, fill form) 1 số lần retry riêng.
- Log chi tiết:
  - Thời gian.
  - Lý do lỗi.
- Chụp screenshot khi lỗi không phục hồi được.

Ví dụ khung retry đơn giản:

```csharp
public static bool Retry(Action action, int maxRetry = 3, int delayMs = 1000)
{
    int attempt = 0;
    while (attempt < maxRetry)
    {
        try
        {
            attempt++;
            action();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Thử lần {attempt}/{maxRetry} lỗi: {ex.Message}");
            if (attempt >= maxRetry)
            {
                return false;
            }
            Thread.Sleep(delayMs);
        }
    }

    return false;
}
```

---

### 5. Tổng kết Phần 9

Bạn đã thấy cách:

- **Tách hàm / tách class**:
  - `BrowserManager` – quản lý WebDriver.
  - `LoginPage` – xử lý riêng trang login.
  - `FormPage` – xử lý form.
  - `WaitHelper` – gom logic Wait.
- Viết một **tool automation**:
  - Có *config* (dù đơn giản).
  - Có *retry*.
  - Có *xử lý lỗi* cơ bản.

Đây là bước đệm để bạn có thể:

- Scale tool lên chạy **nhiều tài khoản**, nhiều version browser.
- Bổ sung các tính năng nâng cao ở PHẦN 10:
  - Headless Chrome.
  - Fake hành vi người dùng.
  - Tránh bị detect automation.
  - Chạy song song nhiều account. 

