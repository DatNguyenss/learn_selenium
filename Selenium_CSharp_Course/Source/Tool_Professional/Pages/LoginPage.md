# Giải thích `LoginPage.cs`

File: `Pages/LoginPage.cs`  
Namespace: `SeleniumCsharpBasics.Pages`

## Mục đích (Page Object)

`LoginPage` là **Page Object** cho màn hình đăng nhập. Class cung cấp các hành động cấp cao:
- nhập username
- nhập password
- bấm login
- đọc message kết quả
- và một method tiện lợi `Login(...)` để thực hiện trọn luồng đăng nhập

## Cấu trúc tổng quan

```6:52:Pages/LoginPage.cs
public sealed class LoginPage
{
    private readonly IWebDriver _driver;

    private readonly By _usernameBy = By.Id("username");
    private readonly By _passwordBy = By.Id("password");
    private readonly By _loginButtonBy = By.Id("btnLogin");
    private readonly By _messageBy = By.Id("loginMessage");

    public LoginPage(IWebDriver driver) => _driver = driver;

    public void EnterUsername(string username) { /* ... */ }
    public void EnterPassword(string password) { /* ... */ }
    public void ClickLogin() { /* ... */ }
    public string GetLoginMessage(int timeoutSeconds = 10) { /* ... */ }
    public bool Login(string username, string password, out string message) { /* ... */ }
}
```

## Giải thích chi tiết

### 1) Driver + locator

```8:13:Pages/LoginPage.cs
private readonly IWebDriver _driver;

private readonly By _usernameBy = By.Id("username");
private readonly By _passwordBy = By.Id("password");
private readonly By _loginButtonBy = By.Id("btnLogin");
private readonly By _messageBy = By.Id("loginMessage");
```

- `_driver`: driver dùng để thao tác trên trang.
- Locator dùng `By.Id(...)` cho 4 phần tử chính của màn login.

### 2) `EnterUsername(username)`

```17:22:Pages/LoginPage.cs
public void EnterUsername(string username)
{
    var el = WaitHelper.WaitVisible(_driver, _usernameBy);
    el.Clear();
    el.SendKeys(username);
}
```

- Chờ field visible rồi clear và nhập.

### 3) `EnterPassword(password)`

```24:29:Pages/LoginPage.cs
public void EnterPassword(string password)
{
    var el = WaitHelper.WaitVisible(_driver, _passwordBy);
    el.Clear();
    el.SendKeys(password);
}
```

- Tương tự username.

### 4) `ClickLogin()`

```31:35:Pages/LoginPage.cs
public void ClickLogin()
{
    var btn = WaitHelper.WaitClickable(_driver, _loginButtonBy);
    btn.Click();
}
```

- Chờ button clickable để giảm lỗi bấm sớm (DOM chưa sẵn sàng / disabled / overlay).

### 5) `GetLoginMessage(timeoutSeconds = 10)`

```37:41:Pages/LoginPage.cs
public string GetLoginMessage(int timeoutSeconds = 10)
{
    var el = WaitHelper.WaitVisible(_driver, _messageBy, timeoutSeconds);
    return el.Text.Trim();
}
```

- Chờ message hiển thị rồi lấy text.
- `Trim()` để ổn định assert (tránh khác biệt do whitespace).

### 6) `Login(username, password, out message)`

```43:51:Pages/LoginPage.cs
public bool Login(string username, string password, out string message)
{
    EnterUsername(username);
    EnterPassword(password);
    ClickLogin();
    message = GetLoginMessage();

    return message.Contains("thành công", StringComparison.OrdinalIgnoreCase);
}
```

Method này gói toàn bộ flow:

- Gọi lần lượt các bước nhập và click.
- Đọc message cuối cùng trả ra qua `out string message`.
- Trả về `bool` dựa trên việc message có chứa chuỗi **"thành công"** (không phân biệt hoa/thường).

Ý nghĩa thiết kế:
- Test có thể viết gọn:
  - vừa lấy được message để assert/log
  - vừa có flag thành công/thất bại để rẽ nhánh

## Ví dụ dùng trong test

```csharp
using SeleniumCsharpBasics.Infrastructure;
using SeleniumCsharpBasics.Pages;

using var browser = new BrowserManager();
browser.OpenUrl("https://example.com/login");

var page = new LoginPage(browser.Driver);
var ok = page.Login("admin", "123456", out var msg);

// Assert ok và/hoặc msg
```

## Lưu ý / edge cases

- **Logic thành công phụ thuộc text**: `message.Contains("thành công", ...)`
  - Nếu UI đổi ngôn ngữ (“success”, “đăng nhập thành công!”, ...) hoặc message thay đổi, điều kiện này sẽ sai.
  - Trong dự án thực tế, hay dùng điều kiện dựa trên URL/redirect, sự xuất hiện của element ở trang sau login, hoặc mã trạng thái hiển thị rõ ràng.

- **Timeout message**:
  - `GetLoginMessage()` chờ tối đa 10s. Nếu server chậm, bạn có thể tăng `timeoutSeconds`.

- **Wait chỉ kiểm tra visible/clickable**:
  - Nếu có spinner/overlay che, đôi khi cần wait thêm điều kiện “overlay biến mất”.

