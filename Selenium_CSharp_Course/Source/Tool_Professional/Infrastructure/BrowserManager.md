# Giải thích `BrowserManager.cs`

File: `Infrastructure/BrowserManager.cs`  
Namespace: `SeleniumCsharpBasics.Infrastructure`

## Mục đích

`BrowserManager` là một class “bao” quanh Selenium `IWebDriver` (ở đây là `ChromeDriver`) để:
- Khởi tạo Chrome với tuỳ chọn **headless** hoặc không.
- Cung cấp `Driver` để các phần khác dùng.
- Đảm bảo đóng trình duyệt đúng cách thông qua `IDisposable` (dùng được với `using`).

## Cấu trúc tổng quan

```6:37:Infrastructure/BrowserManager.cs
public sealed class BrowserManager : IDisposable
{
    public IWebDriver Driver { get; }

    public BrowserManager(bool headless = false) { /* ... */ }
    public void OpenUrl(string url) => Driver.Navigate().GoToUrl(url);
    public void Dispose() { /* ... */ }
}
```

## Giải thích chi tiết từng phần

### 1) Khai báo class: `sealed` + `IDisposable`

```6:6:Infrastructure/BrowserManager.cs
public sealed class BrowserManager : IDisposable
```

- **`sealed`**: không cho class khác kế thừa. Thường dùng để giữ hành vi quản lý tài nguyên (driver) nhất quán.
- **`IDisposable`**: cho phép giải phóng tài nguyên (đóng browser/driver) theo chuẩn .NET.

### 2) Thuộc tính `Driver`

```8:8:Infrastructure/BrowserManager.cs
public IWebDriver Driver { get; }
```

- Expose ra `IWebDriver` để code test/steps gọi Selenium (FindElement, Navigate, Manage, ...).
- Chỉ có `get` (read-only): bên ngoài không gán driver khác vào `BrowserManager`.

### 3) Constructor `BrowserManager(bool headless = false)`

```10:22:Infrastructure/BrowserManager.cs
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
```

Luồng xử lý:

- **Tạo `ChromeOptions`**
  - Đây là nơi cấu hình các “argument” cho Chrome.

- **Nếu headless**
  - `--headless=new`: chạy không mở UI (chế độ headless mới của Chrome).
  - `--window-size=1920,1080`: set kích thước cửa sổ ảo.
    - Quan trọng vì headless thường không có kích thước mặc định ổn định; set kích thước giúp layout/web responsive ít thay đổi → test ổn định hơn.

- **Tạo `ChromeDriver(options)`**
  - Khởi chạy ChromeDriver với options đã cấu hình.

- **Maximize**
  - `Driver.Manage().Window.Maximize();`
  - Lưu ý: ở headless, `Maximize()` có thể không “thực” như UI; nhưng bạn đã set `--window-size` nên vẫn có kích thước mong muốn.

### 4) Hàm `OpenUrl(url)`

```24:24:Infrastructure/BrowserManager.cs
public void OpenUrl(string url) => Driver.Navigate().GoToUrl(url);
```

- Shortcut để điều hướng đến URL.
- Không validate URL; nếu URL sai có thể ném exception từ Selenium/Chrome.

### 5) `Dispose()` – đóng driver an toàn

```26:36:Infrastructure/BrowserManager.cs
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
```

- **`Driver.Quit()`**:
  - Đóng toàn bộ session, đóng browser và tiến trình driver liên quan (đúng hơn `Close()`).
- **Try/catch trống**:
  - Tránh việc lỗi khi cleanup làm fail toàn bộ test run (ví dụ driver đã chết trước đó).
  - Trade-off: nuốt lỗi cleanup nên khó debug nếu driver không thoát sạch.

## Cách sử dụng (khuyến nghị)

Dùng `using` để đảm bảo tự `Dispose()`:

```csharp
using SeleniumCsharpBasics.Infrastructure;

using var browser = new BrowserManager(headless: false);
browser.OpenUrl("https://example.com");

var driver = browser.Driver;
// driver.FindElement(...), ...
```

Headless:

```csharp
using var browser = new BrowserManager(headless: true);
browser.OpenUrl("https://example.com");
```

## Lưu ý / edge cases

- **Chỉ hỗ trợ Chrome**: class này hard-code `ChromeDriver`. Nếu muốn đa trình duyệt (Edge/Firefox) cần mở rộng thiết kế.
- **Đường dẫn ChromeDriver**: `new ChromeDriver(options)` phụ thuộc vào driver đã được cài/đặt đúng (Selenium Manager hoặc PATH/nuget phù hợp).
- **Không thread-safe**: 1 instance driver nên dùng trong 1 luồng/test.
- **Bỏ qua lỗi Dispose**: tiện cho cleanup, nhưng có thể che giấu vấn đề (driver treo/không thoát).

