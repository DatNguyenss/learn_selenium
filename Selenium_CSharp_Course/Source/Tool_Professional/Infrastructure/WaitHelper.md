# Giải thích `WaitHelper.cs`

File: `Infrastructure/WaitHelper.cs`  
Namespace: `SeleniumCsharpBasics.Infrastructure`

## Mục đích

`WaitHelper` là một class **static** giúp viết test Selenium “ổn định” hơn bằng cách:
- Chờ element **hiển thị** (visible) trước khi tương tác.
- Chờ element **có thể click** (clickable) trước khi click.

Thay vì tự tạo `WebDriverWait` ở mọi nơi, bạn gọi trực tiếp:
- `WaitHelper.WaitVisible(driver, by, timeoutSeconds)`
- `WaitHelper.WaitClickable(driver, by, timeoutSeconds)`

## Cấu trúc tổng quan

```7:20:Infrastructure/WaitHelper.cs
public static class WaitHelper
{
    public static IWebElement WaitVisible(IWebDriver driver, By by, int timeoutSeconds = 10) { /* ... */ }
    public static IWebElement WaitClickable(IWebDriver driver, By by, int timeoutSeconds = 10) { /* ... */ }
}
```

## Giải thích chi tiết từng phần

### Import chính

```1:3:Infrastructure/WaitHelper.cs
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
```

- **`OpenQA.Selenium`**: `IWebDriver`, `IWebElement`, `By`.
- **`OpenQA.Selenium.Support.UI`**: `WebDriverWait`.
- **`SeleniumExtras.WaitHelpers`**: `ExpectedConditions` (các điều kiện chờ phổ biến).

### 1) `WaitVisible(driver, by, timeoutSeconds = 10)`

```9:13:Infrastructure/WaitHelper.cs
public static IWebElement WaitVisible(IWebDriver driver, By by, int timeoutSeconds = 10)
{
    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    return wait.Until(ExpectedConditions.ElementIsVisible(by));
}
```

Luồng xử lý:

- Tạo `WebDriverWait` với timeout theo giây.
- `Until(ExpectedConditions.ElementIsVisible(by))` sẽ:
  - poll (kiểm tra lặp) cho đến khi element **tồn tại và đang hiển thị** (Display).
  - trả về `IWebElement` khi đạt điều kiện.
  - nếu hết timeout: ném `WebDriverTimeoutException`.

Khi nào dùng:
- Trước khi đọc text, check hiển thị, hoặc chuẩn bị thao tác tiếp theo mà yêu cầu element đã render xong.

### 2) `WaitClickable(driver, by, timeoutSeconds = 10)`

```15:19:Infrastructure/WaitHelper.cs
public static IWebElement WaitClickable(IWebDriver driver, By by, int timeoutSeconds = 10)
{
    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    return wait.Until(ExpectedConditions.ElementToBeClickable(by));
}
```

- Điều kiện “clickable” thường nghĩa là element **visible** và **enabled** (có thể click).
- Nếu element bị overlay che, hoặc chưa enabled, thường sẽ chờ đến khi có thể click hoặc timeout.

Khi nào dùng:
- Trước khi `.Click()` để giảm flakiness do click quá sớm.

## Cách sử dụng trong code

Ví dụ đăng nhập:

```csharp
using OpenQA.Selenium;
using SeleniumCsharpBasics.Infrastructure;

var username = WaitHelper.WaitVisible(driver, By.Id("username"), timeoutSeconds: 15);
username.SendKeys("admin");

var password = WaitHelper.WaitVisible(driver, By.Id("password"), 15);
password.SendKeys("123456");

var loginBtn = WaitHelper.WaitClickable(driver, By.CssSelector("button[type='submit']"), 15);
loginBtn.Click();
```

## Lưu ý / edge cases

- **Timeout sẽ ném exception**: nếu không tìm thấy/không đạt điều kiện, `Until(...)` ném `WebDriverTimeoutException`. Đây là hành vi tốt để test fail rõ ràng.
- **Mỗi lần gọi tạo `WebDriverWait` mới**: đơn giản, dễ dùng; nhưng nếu gọi cực nhiều có thể cân nhắc tái sử dụng wait (tùy dự án).
- **Polling interval mặc định**: `WebDriverWait` có tần suất poll mặc định (thường 500ms). Nếu cần tinh chỉnh (polling, ignore exceptions) có thể mở rộng helper.
- **`ExpectedConditions` (SeleniumExtras)**: là package “Selenium Extras”. Một số dự án mới có thể tránh dùng và tự viết condition/lambda; nhưng cách hiện tại là phổ biến và dễ hiểu.

