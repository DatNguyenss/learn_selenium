## PHẦN 7 – LOGIN & ĐIỀN FORM

Mục tiêu:

- Viết luồng **tự động đăng nhập website**.
- Xử lý trường hợp **sai mật khẩu**.
- Làm việc với form phức tạp:
  - Dropdown.
  - Checkbox.
  - Radio button.

---

### 1. Tự động đăng nhập website – luồng cơ bản

Giả sử form login:

```html
<form id="loginForm">
    <input id="username" name="username" type="text" />
    <input id="password" name="password" type="password" />
    <button id="btnLogin" type="submit">Đăng nhập</button>

    <div id="loginMessage"></div>
</form>
```

Ta muốn:

1. Mở trang.
2. Điền username, password.
3. Click nút login.
4. Đợi kết quả (thành công / thất bại).

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class SimpleLoginFlow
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

                // Chờ và điền username
                IWebElement username = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                username.Clear();
                username.SendKeys("testuser");

                // Chờ và điền password
                IWebElement password = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                password.Clear();
                password.SendKeys("123456");

                // Chờ nút login clickable rồi click
                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );
                loginButton.Click();

                // Chờ message sau login
                IWebElement message = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("loginMessage"))
                );

                Console.WriteLine("Thông báo sau login: " + message.Text);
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

**Tư duy quan trọng:**

- Mọi bước đều đi kèm **WebDriverWait**:
  - Chờ input visible trước khi gõ.
  - Chờ button clickable trước khi click.
  - Chờ message xuất hiện trước khi đọc.

---

### 2. Xử lý sai mật khẩu

Giả sử:

- Nếu đúng:
  - Hiện `#loginMessage` với text `"Đăng nhập thành công"`.
- Nếu sai:
  - Hiện `#loginMessage` với text `"Sai mật khẩu"` hoặc `"Tài khoản không tồn tại"`.

Ta có thể:

1. Điền tài khoản/mật khẩu.
2. Click login.
3. Chờ `#loginMessage`.
4. Đọc text, phân loại kết quả.

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class LoginWithErrorHandling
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

                string usernameInput = "testuser";
                string passwordInput = "sai_mat_khau";

                IWebElement username = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                username.Clear();
                username.SendKeys(usernameInput);

                IWebElement password = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                password.Clear();
                password.SendKeys(passwordInput);

                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );
                loginButton.Click();

                IWebElement message = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("loginMessage"))
                );

                string msgText = message.Text.Trim();
                Console.WriteLine("Thông báo: " + msgText);

                if (msgText.Contains("thành công", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Login OK, có thể điều hướng trang sau.");
                }
                else if (msgText.Contains("Sai mật khẩu", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Mật khẩu sai, thử lại hoặc log trường hợp này.");
                }
                else
                {
                    Console.WriteLine("Tình huống khác: " + msgText);
                }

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

**Tại sao cần branch theo text message?**

- Đối với tool tự động:
  - Bạn cần biết **tài khoản sống/chết**, **mật khẩu đúng/sai**, bị khóa hay captcha.
  - Dựa vào text hoặc DOM (class CSS) để quyết định hành động tiếp theo.

---

### 3. Điền form phức tạp – Dropdown, Checkbox, Radio

#### 3.1. Dropdown (thẻ `select`)

HTML:

```html
<select id="country" name="country">
    <option value="">-- Chọn quốc gia --</option>
    <option value="vn">Việt Nam</option>
    <option value="us">United States</option>
    <option value="jp">Japan</option>
</select>
```

C# sử dụng `SelectElement`:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumCsharpBasics
{
    internal class DropdownExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/form-demo");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                IWebElement countrySelectElement = wait.Until(
                    drv => drv.FindElement(By.Id("country"))
                );

                var countrySelect = new SelectElement(countrySelectElement);

                // Chọn theo value
                countrySelect.SelectByValue("vn");

                // Hoặc theo text hiển thị
                // countrySelect.SelectByText("Japan");

                Console.WriteLine("Đã chọn quốc gia. Nhấn Enter để thoát.");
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

**Tại sao cần `SelectElement` mà không SendKeys?**

- `SelectElement`:
  - Hiểu rõ cấu trúc select/option.
  - Có API rõ ràng: `SelectByValue`, `SelectByText`, `SelectByIndex`.

---

#### 3.2. Checkbox

HTML:

```html
<label>
    <input type="checkbox" id="agreeTerms" />
    Tôi đồng ý điều khoản
</label>
```

C#:

```csharp
var agreeCheckbox = driver.FindElement(By.Id("agreeTerms"));

// Kiểm tra trạng thái hiện tại
bool isChecked = agreeCheckbox.Selected;

if (!isChecked)
{
    agreeCheckbox.Click();
}
```

**Tư duy:**

- Trước khi click, **luôn kiểm tra `Selected`** nếu bạn muốn đảm bảo trạng thái cuối cùng:
  - Nếu đã checked → không cần click nữa (tránh bật tắt).

---

#### 3.3. Radio button

HTML:

```html
<label>
    <input type="radio" name="gender" value="male" /> Nam
</label>
<label>
    <input type="radio" name="gender" value="female" /> Nữ
</label>
```

C#:

```csharp
var maleRadio = driver.FindElement(By.CssSelector("input[name='gender'][value='male']"));

if (!maleRadio.Selected)
{
    maleRadio.Click();
}
```

**Lưu ý:**

- Các radio cùng group có **name giống nhau**.
- Chọn 1 cái sẽ bỏ chọn cái khác trong cùng group.

---

### 4. Ví dụ: điền form đăng ký đơn giản

Giả sử form:

```html
<form id="registerForm">
    <input id="username" />
    <input id="email" />
    <input id="password" type="password" />

    <select id="country">...</select>

    <input type="checkbox" id="agreeTerms" />

    <button id="btnRegister" type="submit">Đăng ký</button>

    <div id="registerMessage"></div>
</form>
```

Code C#:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class RegisterFormExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/register-demo");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // Username
                IWebElement username = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                username.Clear();
                username.SendKeys("new_user_123");

                // Email
                IWebElement email = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("email"))
                );
                email.Clear();
                email.SendKeys("new_user_123@example.com");

                // Password
                IWebElement password = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                password.Clear();
                password.SendKeys("P@ssw0rd!");

                // Country dropdown
                IWebElement countrySelectElement = wait.Until(
                    drv => drv.FindElement(By.Id("country"))
                );
                var countrySelect = new SelectElement(countrySelectElement);
                countrySelect.SelectByValue("vn");

                // Checkbox agree terms
                IWebElement agreeCheckbox = wait.Until(
                    drv => drv.FindElement(By.Id("agreeTerms"))
                );
                if (!agreeCheckbox.Selected)
                {
                    agreeCheckbox.Click();
                }

                // Click Register
                IWebElement registerButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnRegister"))
                );
                registerButton.Click();

                // Chờ message kết quả
                IWebElement message = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("registerMessage"))
                );

                Console.WriteLine("Kết quả đăng ký: " + message.Text);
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

---

### 5. Lỗi thường gặp khi login & điền form

#### 5.1. Element not found khi login

Nguyên nhân:

- DOM chưa load.
- Locator sai (id thay đổi, trang mới).

**Sửa:**

- Dùng WebDriverWait với locator rõ ràng (By.Id/By.Name/XPath).
- Đảm bảo URL chính xác, đã qua redirect nếu có.

---

#### 5.2. Submit form nhưng server nhận dữ liệu rỗng

Nguyên nhân:

- Framework JS không nhận event change.

**Cách khắc phục:**

- Sau `SendKeys`, gửi thêm `Keys.Tab` hoặc click ra ngoài.
- Đảm bảo không set value bằng JavaScript thô nếu không cần.

---

#### 5.3. Dropdown không phải `select` thật mà là div giả lập

Nhiều UI modern:

- Render dropdown bằng `div`, `li`, `ul`, không dùng `select`.

**Cách xử lý:**

1. Click vào element mở dropdown.
2. Dùng XPath/CssSelector tìm item theo text.
3. Click item.

Ví dụ:

```csharp
// Click mở dropdown
driver.FindElement(By.Id("countryDropdown")).Click();

// Chờ và chọn item
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
IWebElement vnOption = wait.Until(
    ExpectedConditions.ElementIsVisible(
        By.XPath("//ul[@id='countryDropdownList']//li[contains(text(), 'Việt Nam')]")
    )
);
vnOption.Click();
```

---

### 6. Tổng kết Phần 7

Bạn đã biết cách:

- Xây luồng **login tự động**:
  - Điền username/password.
  - Click login.
  - Chờ và đọc kết quả (thành công / thất bại).
- Điền **form phức tạp**:
  - Dropdown (`select`).
  - Checkbox.
  - Radio button.
- Hiểu các lỗi thường gặp khi làm việc với form động.

Các kỹ năng này sẽ được **tổ chức lại** thành hàm, class gọn gàng ở PHẦN 9 để tạo thành **tool automation hoàn chỉnh**.
