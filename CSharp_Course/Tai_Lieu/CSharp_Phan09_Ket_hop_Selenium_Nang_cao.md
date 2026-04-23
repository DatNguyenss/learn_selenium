## PHẦN 9 – KẾT HỢP C# & SELENIUM (NÂNG CAO)

Mục tiêu:

- Nối liền:
  - Nền tảng C# bạn đã học.
  - Giáo trình Selenium C# trước đó.
- Xây dựng **tool automation thực tế**:
  - Dùng C# Core + OOP + File/JSON + Selenium WebDriver.

> Do bạn đã có bộ giáo trình Selenium chi tiết, phần này tập trung **kết nối kiến thức C#** với Selenium, không lặp lại toàn bộ lý thuyết Selenium.

---

### 1. Ôn lại nhanh: C# Core → Selenium

Bạn đã có:

- C# Core:
  - Biến, toán tử, if/else, vòng lặp.
  - Hàm, OOP, collection, LINQ.
  - Ngoại lệ, file, JSON.
  - Async/await.

- Selenium:
  - WebDriver, ChromeDriver.
  - DOM, locator (Id, CSS, XPath).
  - Thao tác gõ, click, đọc dữ liệu.
  - WebDriverWait, ExpectedConditions.
  - Login, form, captcha text.
  - Tổ chức tool chuyên nghiệp (Page Object, helper).

**Mục tiêu bây giờ**: ghép chúng lại thành **1 project hoàn chỉnh**.

---

### 2. Cấu trúc project gợi ý (console + selenium)

Ví dụ project:

```text
SeleniumTool/
  Program.cs
  Models/
    Account.cs
  Infrastructure/
    BrowserManager.cs
    WaitHelper.cs
    Logger.cs
  Pages/
    LoginPage.cs
    FormPage.cs
  Data/
    accounts.json
```

Các phần:

- `Models`:
  - Class C# đơn giản (POCO) – lưu dữ liệu (Account, Config…).
- `Infrastructure`:
  - Selenium helper (BrowserManager, WaitHelper).
  - Logger, Screenshot helper (nếu cần).
- `Pages`:
  - Mỗi class tương ứng 1 trang web → Page Object Model.
- `Data`:
  - File JSON chứa:
    - Danh sách account.
    - Config (URL, timeout…).

---

### 3. Model `Account` & đọc từ JSON

`Models/Account.cs`:

```csharp
namespace SeleniumTool.Models
{
    public class Account
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
```

File `Data/accounts.json` (ví dụ):

```json
[
  { "Username": "user1", "Password": "pass1" },
  { "Username": "user2", "Password": "pass2" }
]
```

Class đọc JSON:

```csharp
using System.Text.Json;
using SeleniumTool.Models;

namespace SeleniumTool.Infrastructure
{
    public static class AccountLoader
    {
        public static List<Account> Load(string path)
        {
            if (!File.Exists(path))
                return new List<Account>();

            string json = File.ReadAllText(path);
            var accounts = JsonSerializer.Deserialize<List<Account>>(json);
            return accounts ?? new List<Account>();
        }
    }
}
```

---

### 4. Kết hợp BrowserManager + LoginPage (đã học ở giáo trình Selenium)

Giả sử bạn dùng lại `BrowserManager`, `LoginPage` từ file Selenium:

```csharp
// BrowserManager: khởi tạo Chrome, headless option, Quit trong Dispose
// LoginPage: nhận IWebDriver, có method Login(username, password, out message)
```

Bạn chỉ cần:

- Trong `Program.cs`:
  - Đọc file accounts.
  - Lặp từng account.
  - Gọi LoginPage.Login.

```csharp
using SeleniumTool.Infrastructure;
using SeleniumTool.Models;
using SeleniumCsharpBasics.Pages; // nơi chứa LoginPage

namespace SeleniumTool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string baseUrl = "https://example.com";
            string loginUrl = $"{baseUrl}/login-demo";
            string accountFile = "Data/accounts.json";

            List<Account> accounts = AccountLoader.Load(accountFile);

            foreach (var acc in accounts)
            {
                Console.WriteLine($"==== Xử lý account {acc.Username} ====");

                using var browser = new BrowserManager(headless: true);

                try
                {
                    browser.OpenUrl(loginUrl);
                    var loginPage = new LoginPage(browser.Driver);

                    bool success = loginPage.Login(acc.Username, acc.Password, out string msg);

                    Console.WriteLine($"Kết quả login: {msg}");

                    if (success)
                    {
                        // TODO: gọi thêm form page, làm thao tác sau login
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi với account {acc.Username}: {ex.Message}");
                    // TODO: ScreenshotHelper
                }

                // delay nhẹ tránh pattern bot
                Thread.Sleep(2000);
            }

            Console.WriteLine("Hoàn thành xử lý các account.");
        }
    }
}
```

Bạn đang:

- Dùng **C# OOP** để tổ chức code (Models, Infrastructure, Pages).
- Dùng **JSON** để lưu cấu hình / danh sách account.
- Dùng **Selenium** để tự động hoá hành vi web.

---

### 5. WebDriverWait & DOM – nhắc lại chỗ quan trọng

Trong các `Page` (LoginPage, FormPage, CaptchaPage...), bạn luôn:

- Dùng **`By.Id`, `By.Name`, `By.XPath`…** dựa trên DOM.
- Kết hợp **`WebDriverWait`**:
  - `ElementIsVisible`.
  - `ElementToBeClickable`.

Ví dụ trong `LoginPage`:

```csharp
public bool Login(string username, string password, out string message)
{
    var userEl = WaitHelper.WaitVisible(_driver, By.Id("username"));
    userEl.Clear();
    userEl.SendKeys(username);

    var passEl = WaitHelper.WaitVisible(_driver, By.Id("password"));
    passEl.Clear();
    passEl.SendKeys(password);

    var loginButton = WaitHelper.WaitClickable(_driver, By.Id("btnLogin"));
    loginButton.Click();

    var msgEl = WaitHelper.WaitVisible(_driver, By.Id("loginMessage"), 10);
    message = msgEl.Text.Trim();

    return message.Contains("thành công", StringComparison.OrdinalIgnoreCase);
}
```

**Tư duy C# + Selenium:**

- C# lo:
  - Cấu trúc code.
  - Xử lý luồng, dữ liệu, JSON.
  - Error handling, logging.
- Selenium lo:
  - Tương tác DOM.
  - Chờ element, thao tác UI.

---

### 6. Automation thực tế – checklist tư duy

Khi bắt đầu 1 project automation thực tế (C# + Selenium), hãy tự hỏi:

1. **Yêu cầu**:
   - Tool cần làm gì? (login, điền form, crawl dữ liệu, …)
2. **Luồng chính**:
   - B1: Đọc config & dữ liệu (JSON/file).
   - B2: Mở browser (headless hay không).
   - B3: Login (Page Login).
   - B4: Thao tác chính (Page X/Y/Z).
   - B5: Lưu kết quả (file/log).
3. **Tổ chức code**:
   - Models – dữ liệu.
   - Pages – thao tác trang.
   - Infrastructure – Selenium helper, logging, screenshot.
4. **Ổn định**:
   - Dùng WebDriverWait, tránh `Thread.Sleep`.
   - Bắt & log exception, chụp screenshot khi lỗi.
5. **Đạo đức & pháp lý**:
   - Chỉ automation cho **mục đích hợp pháp** (test nội bộ, tool cá nhân được phép, không spam).

---

### 7. Phương pháp học gợi ý

- Học chậm – hiểu sâu:
  - Ứng dụng ngay mỗi phần C# vào 1 đoạn tool Selenium nhỏ.
- Mỗi phần có bài tập:
  - C#: xử lý dữ liệu / model.
  - Selenium: thao tác web tương ứng.
- Không copy code mù:
  - Luôn đặt breakpoint, step qua từng dòng:
    - Xem DOM, xem text, xem element.
- Debug:
  - Khi tool chạy sai:
    - Check DOM (Inspect).
    - In log (C#).
    - Chụp screenshot.

---

### 8. Tổng kết PHẦN 9 (C# + Selenium)

Bạn đã:

- Thấy rõ cách **gắn C# Core** vào **Selenium WebDriver**:
  - Dùng OOP & Page Object để tổ chức code.
  - Dùng JSON để lưu account/config.
  - Dùng WebDriverWait để chờ UI.
- Có skeleton cho **tool automation chạy nhiều account**, có log & xử lý lỗi cơ bản.

Từ đây, bạn có thể:

- Chọn 1 website cụ thể (nội bộ/được phép).
- Thiết kế:
  - Model dữ liệu.
  - Page class.
  - Main flow.
- Dần dần nâng cấp:
  - Thêm retry, headless, fake behavior, tránh detect (theo giáo trình Selenium nâng cao). 

