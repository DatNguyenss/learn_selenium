## PHẦN 8 – LỖI KINH ĐIỂN & CÁCH DEBUG SELENIUM

Mục tiêu:

- Nhận diện các lỗi “gặp hoài” trong Selenium.
- Hiểu **tại sao** lỗi xảy ra.
- Biết cách:
  - Debug từng bước.
  - In log.
  - Chụp màn hình khi lỗi.

---

### 1. Các lỗi kinh điển

#### 1.1. `NoSuchElementException` – Element not found

Thông báo thường thấy:

```text
OpenQA.Selenium.NoSuchElementException: no such element: Unable to locate element...
```

**Nguyên nhân:**

- Locator sai (id/name/xpath không đúng).
- Element chưa xuất hiện (DOM chưa load, AJAX chưa xong).
- Element nằm trong **iframe** mà bạn chưa `SwitchTo().Frame()`.

**Cách xử lý:**

- Kiểm tra lại locator:
  - Mở DevTools (F12) → tab Elements → dùng `Ctrl+F` dán XPath/CSS vào để test.
- Dùng **WebDriverWait**:
  - `ElementExists`, `ElementIsVisible`.
- Kiểm tra iframe:
  - Nếu HTML nằm trong `<iframe>` → phải `driver.SwitchTo().Frame(...)`.

---

#### 1.2. `StaleElementReferenceException`

Thông báo:

```text
stale element reference: element is not attached to the page document
```

**Ý nghĩa:**

- Bạn đang giữ một biến `IWebElement` trỏ tới một element cũ.
- DOM đã **reload / render lại**, element đó **không còn** trong DOM.

Ví dụ:

```csharp
var element = driver.FindElement(By.Id("price"));

// Trang reload / AJAX update thay DOM

Console.WriteLine(element.Text); // StaleElementReferenceException
```

**Tại sao xảy ra?**

- Bất kỳ khi nào trang:
  - `location.reload()`.
  - AJAX cập nhật lại container lớn (SPA).
  - Bạn chuyển trang khác.

`IWebElement` cũ không còn hợp lệ.

**Cách sửa:**

- **Không tái sử dụng** element quá lâu.
- Khi biết trang đã thay đổi, hãy:

```csharp
// Tìm lại element sau khi DOM update
var element = driver.FindElement(By.Id("price"));
```

Hoặc dùng WebDriverWait với lambda:

```csharp
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

IWebElement priceElement = wait.Until(drv =>
{
    try
    {
        var el = drv.FindElement(By.Id("price"));
        // Có thể thêm điều kiện nếu cần
        return el;
    }
    catch (StaleElementReferenceException)
    {
        return null!;
    }
});
```

---

#### 1.3. File bị lock khi build (chromedriver.exe bị khoá)

Lỗi kiểu:

```text
Cannot copy file chromedriver.exe because it is being used by another process
```

**Nguyên nhân:**

- Bạn mở ChromeDriver mà **không gọi `driver.Quit()`** khi kết thúc.
- Process `chromedriver.exe` / `chrome.exe` vẫn chạy nền.

**Cách xử lý:**

- Luôn dùng `try/finally`:

```csharp
IWebDriver? driver = null;
try
{
    driver = new ChromeDriver();
    // ...
}
finally
{
    driver?.Quit();
}
```

- Nếu lỡ bị lock:
  - Tắt process bằng Task Manager.
  - Chỉnh code để sau này luôn gọi `Quit()`.

---

#### 1.4. SeleniumExtras / ExpectedConditions không tồn tại

Với các version Selenium mới:

- `ExpectedConditions` chuyển sang namespace/hỗ trợ khác (DotNetSeleniumExtras).

Lỗi kiểu:

```text
The name 'ExpectedConditions' does not exist in the current context
```

**Cách sửa:**

- Cài package:
  - `DotNetSeleniumExtras.WaitHelpers`
- Thêm namespace:

```csharp
using SeleniumExtras.WaitHelpers;
```

Hoặc:

- Không dùng `ExpectedConditions`, thay vào đó tự viết lambda trong `Wait.Until`.

---

### 2. Cách debug Selenium – từng bước

#### 2.1. Debug bằng breakpoint trong Visual Studio

Tư duy:

- Selenium code cũng chỉ là C#, nên bạn có thể:
  - Đặt breakpoint.
  - Bấm F10 (Step Over), F11 (Step Into).
  - Xem giá trị biến, text element, URL hiện tại, v.v.

Ví dụ:

```csharp
var username = driver.FindElement(By.Id("username")); // Đặt breakpoint ở đây
username.SendKeys("testuser");
```

Khi debug:

- Tạm dừng tại breakpoint.
- Kiểm tra:
  - `username.Displayed`, `username.Enabled`.
  - `driver.Url`.
  - `driver.PageSource` nếu cần.

**Tại sao nên debug bước một?**

- Thấy rõ **DOM đang ở trạng thái nào** tại từng bước.
- Dễ phát hiện:
  - Bạn vào nhầm URL.
  - Element chưa visible.

---

#### 2.2. In log ra console / file

Đơn giản nhất:

```csharp
Console.WriteLine("Đang ở URL: " + driver.Url);
Console.WriteLine("Tìm element username...");
```

Nâng cao hơn:

- Viết 1 class Logger đơn giản:

```csharp
public static class Logger
{
    public static void Info(string message)
    {
        Console.WriteLine($"[INFO] {DateTime.Now:HH:mm:ss} - {message}");
    }

    public static void Error(string message, Exception ex)
    {
        Console.WriteLine($"[ERROR] {DateTime.Now:HH:mm:ss} - {message} - {ex.Message}");
    }
}
```

Sử dụng:

```csharp
Logger.Info("Mở trang login");
driver.Navigate().GoToUrl("https://example.com/login");

Logger.Info("Điền username");
username.SendKeys("abc");
```

---

#### 2.3. Chụp màn hình khi lỗi

Đây là cách rất hiệu quả để:

- Sau khi tool chạy ẩn (headless), bạn **xem lại màn hình lúc lỗi xảy ra**.

Ví dụ helper:

```csharp
using OpenQA.Selenium;
using System;
using System.IO;

public static class ScreenshotHelper
{
    public static void TakeScreenshot(IWebDriver driver, string filePrefix = "error")
    {
        try
        {
            var screenshotDriver = driver as ITakesScreenshot;
            if (screenshotDriver == null) return;

            Screenshot screenshot = screenshotDriver.GetScreenshot();

            string folder = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
            Directory.CreateDirectory(folder);

            string fileName = $"{filePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            string fullPath = Path.Combine(folder, fileName);

            screenshot.SaveAsFile(fullPath, ScreenshotImageFormat.Png);

            Console.WriteLine("Đã lưu screenshot tại: " + fullPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Không thể chụp screenshot: " + ex.Message);
        }
    }
}
```

Sử dụng khi bắt exception:

```csharp
try
{
    // ... code Selenium ...
}
catch (Exception ex)
{
    Console.WriteLine("Có lỗi xảy ra: " + ex.Message);
    ScreenshotHelper.TakeScreenshot(driver, "exception");
    throw;
}
```

---

### 3. Ví dụ nhỏ: khung chương trình có debug & screenshot

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class DebugExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                Logger.Info("Mở trang login demo");
                driver.Navigate().GoToUrl("https://example.com/login-demo");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                Logger.Info("Chờ và điền username");
                IWebElement username = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                username.Clear();
                username.SendKeys("testuser");

                Logger.Info("Chờ và điền password");
                IWebElement password = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                password.Clear();
                password.SendKeys("123456");

                Logger.Info("Click login");
                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );
                loginButton.Click();

                Logger.Info("Chờ message kết quả");
                IWebElement message = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("loginMessage"))
                );

                Logger.Info("Kết quả: " + message.Text);
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Logger.Error("Lỗi trong quá trình chạy Selenium", ex);
                if (driver != null)
                {
                    ScreenshotHelper.TakeScreenshot(driver, "debug_error");
                }
            }
            finally
            {
                driver?.Quit();
            }
        }
    }
}
```

---

### 4. Tổng kết Phần 8

Bạn đã nắm:

- Các lỗi kinh điển:
  - `NoSuchElementException`.
  - `StaleElementReferenceException`.
  - File bị lock khi build.
  - Vấn đề với SeleniumExtras / ExpectedConditions.
- Kỹ thuật debug:
  - Breakpoint & step trong Visual Studio.
  - In log đơn giản.
  - Chụp screenshot khi lỗi để phân tích.

Những kỹ thuật này là nền tảng để bạn có thể **viết tool automation ổn định, dễ debug**, đặc biệt khi ta bắt đầu **tổ chức code** thành nhiều hàm/class ở PHẦN 9 và chạy nhiều account / headless ở PHẦN 10. 

