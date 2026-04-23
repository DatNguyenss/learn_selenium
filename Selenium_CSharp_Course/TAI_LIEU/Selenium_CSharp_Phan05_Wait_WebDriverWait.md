## PHẦN 5 – WAIT (BẮT BUỘC BIẾT) – WEB DRIVER WAIT

Đây là phần **sống còn** để script Selenium ổn định.

---

### 1. Tại sao `Thread.Sleep` là sai?

`Thread.Sleep(5000)` nghĩa là:

- Bắt chương trình **dừng cứng 5 giây**, không làm gì khác.
- **Không quan tâm** trang đã load xong hay chưa.

Vấn đề:

- Nếu mạng chậm → 5 giây **không đủ**, element chưa xuất hiện → lỗi `NoSuchElementException`.
- Nếu mạng nhanh → 5 giây **quá thừa**, tốn thời gian test/tool.
- Bạn sẽ phải **đoán thời gian ngủ**, càng phức tạp càng khó bảo trì.

**Tư duy đúng:**

- Thay vì “ngủ cứng”, ta **chờ có điều kiện**:
  - Chờ đến khi **element xuất hiện**.
  - Chờ đến khi **element visible**.
  - Chờ đến khi **click được**, hoặc **text đổi**.
- Đây chính là lý do tồn tại của **WebDriverWait**.

---

### 2. WebDriverWait – khái niệm và cách dùng cơ bản

`WebDriverWait` là một class (trong `OpenQA.Selenium.Support.UI`) cho phép:

- Định nghĩa **thời gian tối đa** cần chờ (timeout).
- Trong khoảng đó, **lặp lại nhiều lần** để kiểm tra một điều kiện (ExpectedCondition).
- Nếu điều kiện thỏa mãn → trả về ngay, **không cần chờ hết timeout**.

Gói cần thiết:

- `Selenium.Support`
- Ngoài ra ta thường dùng `SeleniumExtras.WaitHelpers` để dùng sẵn `ExpectedConditions`.

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class WebDriverWaitBasic
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/login-demo");

                // Tạo WebDriverWait với timeout 10 giây
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // Chờ đến khi ô username xuất hiện (visible)
                IWebElement usernameInput = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );

                usernameInput.SendKeys("testuser");

                // Chờ đến khi ô password xuất hiện
                IWebElement passwordInput = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );

                passwordInput.SendKeys("123456");

                // Chờ nút login clickable
                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );

                loginButton.Click();

                Console.WriteLine("Đã login xong với WebDriverWait. Nhấn Enter để thoát.");
                Console.ReadLine();
            }
            finally
            {
                driver?.Quit();
            }
        }
    }
}
```

**Tại sao tốt hơn `Thread.Sleep`?**

- Nếu element xuất hiện **sau 1 giây**, `Wait.Until` trả về sau 1 giây, không chờ đủ 10.
- Nếu element không bao giờ xuất hiện:
  - Sau 10 giây mới ném exception, có stack trace rõ ràng.

---

### 3. Các ExpectedConditions quan trọng

Các hàm trong `SeleniumExtras.WaitHelpers.ExpectedConditions`:

- `ElementExists`
- `ElementIsVisible`
- `ElementToBeClickable`

#### 3.1. `ElementExists`

Điều kiện:

- Element **tồn tại trong DOM**, nhưng **chưa chắc nhìn thấy**.

Ví dụ:

```csharp
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

IWebElement element = wait.Until(
    ExpectedConditions.ElementExists(By.Id("hiddenElement"))
);
```

Dùng khi:

- Bạn chỉ cần biết **nó đã có trong DOM** (ví dụ cho logging, tính toán).
- Không quan tâm UI, display none hay không.

---

#### 3.2. `ElementIsVisible`

Điều kiện:

- Element:
  - Tồn tại trong DOM.
  - `Displayed == true` (visible trên UI).

Ví dụ:

```csharp
IWebElement visibleElement = wait.Until(
    ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success"))
);
```

Dùng khi:

- Bạn cần **thao tác với element hiển thị** (gõ chữ, đọc text hiển thị).

---

#### 3.3. `ElementToBeClickable`

Điều kiện:

- Element:
  - Visible.
  - Enabled (có thể thao tác).

Ví dụ:

```csharp
IWebElement clickableButton = wait.Until(
    ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Đăng nhập']"))
);
clickableButton.Click();
```

Dùng khi:

- Muốn **click an toàn**, tránh các trường hợp:
  - Nút còn đang disabled.
  - Nút đang bị overlay loading.

---

### 4. Ví dụ tổng hợp: chờ login thành công / thất bại

Giả sử trang login:

- Thành công:
  - Hiện label `#welcomeMessage` chứa text `"Xin chào"`.
- Sai mật khẩu:
  - Hiện label `#errorMessage` chứa text `"Sai mật khẩu"`.

Ta có thể chờ **một trong hai kết quả**:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class LoginResultWithWait
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/login-demo");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // Nhập tài khoản
                IWebElement username = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                username.Clear();
                username.SendKeys("testuser");

                IWebElement password = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                password.Clear();
                password.SendKeys("sai_mat_khau");

                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );
                loginButton.Click();

                // Sau khi click, chờ 1 trong 2 kết quả:
                //  - thông báo lỗi
                //  - hoặc welcome
                bool isLoginSuccess = false;

                try
                {
                    // Thử chờ welcome trước
                    IWebElement welcome = wait.Until(
                        ExpectedConditions.ElementIsVisible(By.Id("welcomeMessage"))
                    );
                    Console.WriteLine("Login thành công: " + welcome.Text);
                    isLoginSuccess = true;
                }
                catch (WebDriverTimeoutException)
                {
                    // Không thấy welcome, thử xem có error không
                    IWebElement error = wait.Until(
                        ExpectedConditions.ElementIsVisible(By.Id("errorMessage"))
                    );
                    Console.WriteLine("Login thất bại: " + error.Text);
                }

                Console.WriteLine("Kết quả login: " + (isLoginSuccess ? "THÀNH CÔNG" : "THẤT BẠI"));
                Console.ReadLine();
            }
            finally
            {
                driver?.Quit();
            }
        }
    }
}
```

**Tư duy:**

- Không đoán `Sleep(3000)` xem server trả lời kịp không.
- Mà **chủ động chờ sự kiện kết quả** trên UI.

---

### 5. Tự viết Wait khi thiếu ExpectedConditions

`ExpectedConditions` không phải lúc nào cũng đủ nhu cầu:

- Ví dụ:
  - Chờ cho đến khi **text của element chứa một đoạn cụ thể**.
  - Chờ đến khi **số lượng row trong bảng > 0**.

Ta có thể dùng `WebDriverWait.Until` với **lambda**:

```csharp
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

IWebElement element = wait.Until(drv =>
{
    var el = drv.FindElement(By.Id("resultMessage"));
    if (el.Displayed && el.Text.Contains("Hoàn tất"))
    {
        return el; // điều kiện thỏa mãn -> trả về element
    }

    return null!; // điều kiện chưa thỏa -> tiếp tục chờ
});

Console.WriteLine("Thông báo kết thúc: " + element.Text);
```

Hoặc chờ số row trong table:

```csharp
var table = wait.Until(drv =>
{
    var rows = drv.FindElements(By.CssSelector("#dataTable tbody tr"));
    if (rows.Count > 0)
    {
        return drv.FindElement(By.Id("dataTable"));
    }
    return null!;
});
```

**Bản chất:**

- Hàm truyền vào `Until`:
  - Được gọi lặp lại liên tục cho tới khi:
    - Trả về **khác null** (hoặc true) → coi là thành công.
    - Hoặc hết timeout → ném `WebDriverTimeoutException`.

---

### 6. Thiết kế helper Wait dùng lại nhiều nơi

Ta có thể viết class helper:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

public static class WaitHelper
{
    public static IWebElement WaitVisible(this IWebDriver driver, By by, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(ExpectedConditions.ElementIsVisible(by));
    }

    public static IWebElement WaitClickable(this IWebDriver driver, By by, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(ExpectedConditions.ElementToBeClickable(by));
    }

    public static bool WaitTextContains(this IWebDriver driver, By by, string text, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));

        return wait.Until(drv =>
        {
            try
            {
                var el = drv.FindElement(by);
                return el.Text.Contains(text);
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        });
    }
}
```

Sử dụng:

```csharp
// Chờ và lấy luôn element visible
var username = driver.WaitVisible(By.Id("username"));
username.SendKeys("abc");

// Chờ clickable
var btn = driver.WaitClickable(By.Id("btnSubmit"));
btn.Click();

// Chờ text chứa
bool hasSuccess = driver.WaitTextContains(By.Id("status"), "Thành công", 15);
```

**Tại sao nên viết helper?**

- Giảm lặp code.
- Ép bản thân luôn **dùng Wait đúng cách**, không quên.

---

### 7. Lỗi thường gặp khi dùng WebDriverWait

#### 7.1. Quên cài `Selenium.Support` hoặc `SeleniumExtras`

- Không nhận `WebDriverWait` hoặc `ExpectedConditions`.

**Cách sửa:**

- Đảm bảo đã cài:
  - `Selenium.Support`
  - `DotNetSeleniumExtras.WaitHelpers` (tuỳ version Selenium – có thể thay đổi).
- Thêm namespace:

```csharp
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
```

---

#### 7.2. Timeout quá ngắn

- Bạn set `TimeSpan.FromSeconds(2)` nhưng mạng/server chậm hơn.

**Tư duy:**

- Chọn timeout dựa trên:
  - Đặc tính hệ thống.
  - Trải nghiệm thực tế.
- Có thể chia:
  - `ShortWait` (3–5s) cho thao tác nhỏ.
  - `LongWait` (15–30s) cho thao tác nặng (upload, xử lý report).

---

#### 7.3. Bên trong lambda của `Until` tự ném exception

Ví dụ:

```csharp
wait.Until(d =>
{
    var el = d.FindElement(By.Id("something")); // nếu chưa có sẽ ném NoSuchElementException
    return el.Text.Contains("done");
});
```

Điều này **vẫn OK** vì WebDriverWait sẽ **bắt `NoSuchElementException`** và thử lại.

Nhưng nếu bạn ném exception khác (NullReference, Format, …) thì:

- Wait sẽ dừng ngay, không retry.

**Cách tốt:**

- Bọc trong `try/catch` và **return false** khi chưa ok.

---

### 8. Tổng kết Phần 5

Bạn cần nắm:

- Vì sao **`Thread.Sleep` là cách chờ tệ** trong automation.
- Cách dùng `WebDriverWait` để:
  - `ElementExists`
  - `ElementIsVisible`
  - `ElementToBeClickable`
- Cách **tự viết điều kiện Wait** bằng lambda khi không có sẵn `ExpectedConditions`.
- Thiết kế helper Wait để dùng lại, giúp code sạch và ít lỗi.

Những kiến thức này sẽ được dùng **rất nhiều** trong:

- **Login & điền form** (PHẦN 7).
- **Xử lý captcha & input khó** (PHẦN 6).
- **Tổ chức tool chuyên nghiệp** (PHẦN 9).
