# Giải thích `FormPage.cs`

File: `Pages/FormPage.cs`  
Namespace: `SeleniumCsharpBasics.Pages`

## Mục đích (Page Object)

`FormPage` là một **Page Object** đại diện cho trang form đăng ký/điền thông tin. Class này gom toàn bộ:
- locator (`By.Id(...)`) của các element trên form
- hành động (fill/select/click) thành các method rõ nghĩa

Nhờ đó code test sẽ “sạch” hơn: test chỉ gọi `FillBasicInfo`, `SelectCountry`, `AcceptTerms`, `Submit`, `GetResultMessage` thay vì thao tác trực tiếp `FindElement` rải rác.

## Cấu trúc tổng quan

```7:63:Pages/FormPage.cs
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

    public void FillBasicInfo(string username, string email, string password) { /* ... */ }
    public void SelectCountry(string countryValue) { /* ... */ }
    public void AcceptTerms() { /* ... */ }
    public void Submit() { /* ... */ }
    public string GetResultMessage(int timeoutSeconds = 10) { /* ... */ }
}
```

## Giải thích chi tiết

### 1) `IWebDriver _driver`

```9:9:Pages/FormPage.cs
private readonly IWebDriver _driver;
```

- Lưu driver được truyền từ ngoài vào (thường từ `BrowserManager.Driver`).
- `readonly` để đảm bảo cùng một driver được dùng xuyên suốt vòng đời page object.

### 2) Các locator `By ... = By.Id(...)`

```11:17:Pages/FormPage.cs
private readonly By _usernameBy = By.Id("username");
private readonly By _emailBy = By.Id("email");
private readonly By _passwordBy = By.Id("password");
private readonly By _countrySelectBy = By.Id("country");
private readonly By _agreeTermsBy = By.Id("agreeTerms");
private readonly By _submitButtonBy = By.Id("btnRegister");
private readonly By _messageBy = By.Id("registerMessage");
```

- Đây là “bản đồ” của form.
- Ưu điểm:
  - Khi UI đổi id, bạn chỉ sửa 1 chỗ.
  - Method phía dưới dễ đọc vì chỉ dùng `_usernameBy` thay vì lặp `By.Id("username")`.

### 3) Constructor

```19:19:Pages/FormPage.cs
public FormPage(IWebDriver driver) => _driver = driver;
```

- Page object không tự tạo driver, mà **nhận driver** từ test/framework (đúng best practice).

### 4) `FillBasicInfo(username, email, password)`

```21:34:Pages/FormPage.cs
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
```

- Dùng `WaitHelper.WaitVisible(...)` để đảm bảo element đã render và visible trước khi thao tác.
- `Clear()` trước khi `SendKeys(...)` để tránh dữ liệu cũ/auto-fill làm sai test.
- Gom 3 field cơ bản vào 1 method giúp test gọn hơn.

### 5) `SelectCountry(countryValue)`

```36:41:Pages/FormPage.cs
public void SelectCountry(string countryValue)
{
    var countryEl = WaitHelper.WaitVisible(_driver, _countrySelectBy);
    var select = new SelectElement(countryEl);
    select.SelectByValue(countryValue);
}
```

- `SelectElement` (Selenium Support) dùng cho thẻ `<select>`.
- `SelectByValue(countryValue)` chọn option theo thuộc tính `value="..."`.
  - Nghĩa là `countryValue` phải đúng với `value` trong HTML (không phải text hiển thị).

### 6) `AcceptTerms()`

```43:50:Pages/FormPage.cs
public void AcceptTerms()
{
    var checkEl = WaitHelper.WaitVisible(_driver, _agreeTermsBy);
    if (!checkEl.Selected)
    {
        checkEl.Click();
    }
}
```

- Chỉ click nếu checkbox **chưa được tick** (`Selected == false`).
- Điều này làm test idempotent hơn: gọi `AcceptTerms()` nhiều lần vẫn luôn “đảm bảo đã tick”.

### 7) `Submit()`

```52:56:Pages/FormPage.cs
public void Submit()
{
    var btn = WaitHelper.WaitClickable(_driver, _submitButtonBy);
    btn.Click();
}
```

- Dùng `WaitClickable` để giảm flaky do bấm khi button chưa sẵn sàng.

### 8) `GetResultMessage(timeoutSeconds = 10)`

```58:62:Pages/FormPage.cs
public string GetResultMessage(int timeoutSeconds = 10)
{
    var msgEl = WaitHelper.WaitVisible(_driver, _messageBy, timeoutSeconds);
    return msgEl.Text.Trim();
}
```

- Chờ message hiện ra rồi lấy text.
- `Trim()` để bỏ khoảng trắng thừa.

## Ví dụ dùng trong test

```csharp
using SeleniumCsharpBasics.Infrastructure;
using SeleniumCsharpBasics.Pages;

using var browser = new BrowserManager(headless: false);
browser.OpenUrl("https://example.com/form");

var page = new FormPage(browser.Driver);
page.FillBasicInfo("testuser", "test@mail.com", "P@ssw0rd");
page.SelectCountry("VN");
page.AcceptTerms();
page.Submit();

var msg = page.GetResultMessage(15);
// Assert msg ...
```

## Lưu ý / edge cases

- **`SelectByValue`**: nếu UI dùng text (ví dụ “Vietnam”) nhưng value khác (ví dụ “VN”), bạn phải truyền đúng `value`.
- **Wait**: bạn đã bọc wait ở hầu hết thao tác; nếu trang có animation/overlay, đôi khi cần thêm điều kiện wait khác (invisible overlay, ajax done, ...).
- **Hard-code id**: ổn cho demo/training; dự án lớn có thể tách locator ra constants hoặc dùng data-test-id.

