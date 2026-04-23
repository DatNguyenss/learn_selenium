## PHẦN 10 – NÂNG CAO (HEADLESS, FAKE BEHAVIOR, TRÁNH BỊ DETECT, CHẠY NHIỀU ACCOUNT)

Phần này tập trung vào **kinh nghiệm thực chiến**:

- Headless Chrome.
- Fake hành vi người dùng.
- Giảm rủi ro bị detect automation.
- Gợi ý cách chạy nhiều account.

> Lưu ý: không có cách nào “vô đối” tránh bị detect 100%. Mục tiêu là **giảm nghi ngờ**, chứ không phải bypass mọi hệ thống chống bot.

---

### 1. Headless Chrome – chạy không giao diện

Đã giới thiệu sơ ở PHẦN 2, giờ tóm lại với cách cấu hình chuẩn hơn.

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics.Advanced
{
    internal class HeadlessDemo
    {
        static void Main(string[] args)
        {
            var options = new ChromeOptions();

            // Headless mode
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");

            // Một số flag thường dùng
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            using IWebDriver driver = new ChromeDriver(options);

            driver.Navigate().GoToUrl("https://example.com");

            Console.WriteLine("Đã chạy headless, title trang: " + driver.Title);
        }
    }
}
```

**Ưu điểm:**

- Chạy được trên server không có GUI.
- Nhanh hơn, ít nhấp nháy.

**Nhược điểm:dxz**

- Một số trang **phát hiện headless**.
- Layout có thể khác nhẹ.

---

### 2. Fake user behavior (giả lập hành vi người dùng)

Mục đích:

- Tránh pattern “robot”:
  - Load trang xong là click/gõ tức thì.
  - Di chuyển cực kỳ chính xác, tốc độ cố định.

Kỹ thuật:

1. **Random delay nhỏ** giữa các bước.
2. **Gõ chữ chậm** với thời gian mỗi ký tự hơi khác nhau.
3. **Cuộn trang (scroll)** như user.

---

#### 2.1. Random delay nhỏ giữa các hành động

```csharp
using System;
using System.Threading;

public static class Humanizer
{
    private static readonly Random _rand = new();

    public static void RandomDelay(int minMs = 300, int maxMs = 800)
    {
        int delay = _rand.Next(minMs, maxMs);
        Thread.Sleep(delay);
    }
}
```

Sử dụng:

```csharp
// Sau khi load trang
Humanizer.RandomDelay();

username.SendKeys("testuser");
Humanizer.RandomDelay();

password.SendKeys("123456");
Humanizer.RandomDelay();

loginButton.Click();
```

---

#### 2.2. Gõ chữ chậm với delay ngẫu nhiên

```csharp
using System;
using System.Threading;
using OpenQA.Selenium;

public static class TypingHumanizer
{
    private static readonly Random _rand = new();

    public static void TypeLikeHuman(IWebElement element, string text, int minMs = 50, int maxMs = 200)
    {
        element.Clear();

        foreach (char c in text)
        {
            element.SendKeys(c.ToString());
            int delay = _rand.Next(minMs, maxMs);
            Thread.Sleep(delay);
        }
    }
}
```

---

#### 2.3. Cuộn trang (scroll) từ từ

```csharp
using OpenQA.Selenium;

public static class ScrollHelper
{
    public static void ScrollToBottomSlow(IWebDriver driver, int step = 300, int delayMs = 300)
    {
        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
        long height = Convert.ToInt64(js.ExecuteScript("return document.body.scrollHeight"));
        long current = 0;

        while (current < height)
        {
            current += step;
            js.ExecuteScript($"window.scrollTo(0, {current});");
            Thread.Sleep(delayMs);
        }
    }
}
```

---

### 3. Tránh bị detect automation – một số kinh nghiệm

Những thứ website hay check:

- **Thuộc tính `navigator.webdriver`** (true khi browser bị điều khiển bởi WebDriver).
- User-Agent, các flag “--headless”.
- Tốc độ thao tác, pattern hành vi.

> Lưu ý: nhiều cách “disable webdriver flag” luôn chạy sau đuổi với hệ thống chống bot, không đảm bảo lâu dài.

Một số mẹo cơ bản:

- **Không dùng sleep cố định** giống hệt nhau mọi lần.
- Đừng chạy quá nhanh 1 cách vô lý.
- Thỉnh thoảng:
  - Scroll lên/xuống nhẹ.
  - Dừng ngắn trước khi click button quan trọng.

Ví dụ:

```csharp
IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

// Scroll đến element mục tiêu
js.ExecuteScript("arguments[0].scrollIntoView({ behavior: 'smooth', block: 'center' });", btn);
Humanizer.RandomDelay(500, 1200);

btn.Click();
```

---

### 4. Chạy nhiều account – tư duy & skeleton

Mục tiêu:

- Có 1 danh sách account:

```text
user1;pass1
user2;pass2
user3;pass3
...
```

- Tool:
  - Lặp qua từng account.
  - Đăng nhập.
  - Làm thao tác (ví dụ: điền form, check trạng thái).

> Ở đây ví dụ chạy **tuần tự**. Chạy song song (multi-thread) cần chú ý đến resource & anti-bot, nên mình chỉ phác thảo ý tưởng.

---

#### 4.1. Cấu trúc dữ liệu account

```csharp
public class AccountInfo
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
```

Đọc từ file:

```csharp
public static class AccountLoader
{
    public static List<AccountInfo> LoadFromFile(string path)
    {
        var list = new List<AccountInfo>();
        var lines = File.ReadAllLines(path);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length >= 2)
            {
                list.Add(new AccountInfo
                {
                    Username = parts[0].Trim(),
                    Password = parts[1].Trim()
                });
            }
        }

        return list;
    }
}
```

---

#### 4.2. Vòng lặp chạy nhiều account (đơn luồng)

```csharp
using SeleniumCsharpBasics.Infrastructure;
using SeleniumCsharpBasics.Pages;

namespace SeleniumCsharpBasics.Advanced
{
    internal class MultiAccountRunner
    {
        static void Main(string[] args)
        {
            string baseUrl = "https://example.com";
            string loginUrl = $"{baseUrl}/login-demo";

            List<AccountInfo> accounts = AccountLoader.LoadFromFile("accounts.txt");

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
                        // Thực hiện thêm thao tác cho account đã login...
                        // Ví dụ: vào trang profile, check thông tin, v.v.
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi với account {acc.Username}: {ex.Message}");
                    // Có thể screenshot tại đây nếu muốn
                }

                // Random delay giữa các account để tránh pattern bot
                Humanizer.RandomDelay(2000, 5000);
            }

            Console.WriteLine("Đã xử lý xong danh sách account. Nhấn Enter để thoát.");
            Console.ReadLine();
        }
    }
}
```

**Tư duy:**

- Mỗi account mở 1 browser riêng (giải phóng khi xong).
- Có thể dùng headless cho nhẹ.
- Thêm delay giữa các account để đỡ giống spam bot.

---

### 5. Cảnh báo & giới hạn

- Selenium sinh ra để:
  - **Automation test**.
  - Hỗ trợ thao tác lặp lại, tool nội bộ.
- Không nên:
  - Dùng Selenium để spam, tấn công hệ thống, hoặc vi phạm điều khoản sử dụng.

> Kiến thức trong phần này dùng cho **mục đích chính đáng**: test, quản lý nhiều account hợp lệ, tool hỗ trợ công việc.

---

### 6. Tổng kết Phần 10 và toàn bộ giáo trình

Ở phần nâng cao, bạn đã:

- Biết cách chạy **Headless Chrome** với option phù hợp.
- Xây được 1 số helper:
  - `Humanizer.RandomDelay`, `TypeLikeHuman`.
  - Scroll trang từ từ.
- Nắm tư duy:
  - **Giảm pattern bot** bằng hành vi gần người hơn.
  - Chạy **nhiều account** tuần tự, có delay, logging.

Toàn bộ lộ trình từ PHẦN 1 đến PHẦN 10 đã cung cấp:

- Nền tảng Selenium WebDriver C#.
- Cách:
  - Điều khiển trình duyệt.
  - Tìm element (DOM/XPath/CSS).
  - Thao tác người dùng (gõ, click, đọc dữ liệu).
  - Dùng **WebDriverWait** thay cho `Thread.Sleep`.
  - Xử lý captcha text, login, form phức tạp.
  - Debug & tổ chức code thành tool chuyên nghiệp.

Từ đây, bạn có thể:

- Bắt đầu **tự chọn 1 website cụ thể** (VD: 1 trang nội bộ của bạn) và:
  - Viết tool login.
  - Điền form.
  - Lưu kết quả (log file/DB).
- Nếu bạn muốn, mình có thể cùng bạn thiết kế **một project Selenium C# hoàn chỉnh cụ thể** dựa trên một website thật mà bạn đưa, rồi refactor theo hướng Page Object Model + cấu hình đầy đủ.
