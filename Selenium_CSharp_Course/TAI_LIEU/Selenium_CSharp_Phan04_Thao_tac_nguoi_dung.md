## PHẦN 4 – THAO TÁC NGƯỜI DÙNG (GÕ CHỮ, CLICK, LẤY DỮ LIỆU)

Trong phần này ta xem:

- **Gõ chữ** với `SendKeys`, `Clear`, gõ chậm như người thật.
- **Click**: thường, khi element bị che, và click bằng JavaScript.
- Cách **lấy dữ liệu** từ trang (text, attribute) và hiểu vì sao đôi khi “chỉ đọc được vài chữ”.

> Lưu ý: trong các ví dụ thực tế, thay `https://example.com/...` bằng trang demo hoặc trang thật bạn đang test.

---

### 1. Gõ chữ – `SendKeys`, `Clear`, gõ chậm như người thật

#### 1.1. Ví dụ cơ bản với SendKeys + Clear

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics
{
    internal class TypingExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                var options = new ChromeOptions();
                driver = new ChromeDriver(options);
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/login-demo");

                // Tìm ô username theo Id
                var usernameInput = driver.FindElement(By.Id("username"));

                // Xoá nội dung cũ (nếu có)
                usernameInput.Clear();

                // Gõ chuỗi
                usernameInput.SendKeys("my_username");

                // Tìm ô password theo Name
                var passwordInput = driver.FindElement(By.Name("password"));
                passwordInput.Clear();
                passwordInput.SendKeys("my_password");

                Console.WriteLine("Đã gõ username + password. Nhấn Enter để thoát.");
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

**Tại sao cần `Clear()` trước khi `SendKeys()`?**

- Trên một số form, ô input có thể đã có giá trị mặc định (default value).
- Nếu không `Clear()`, bạn sẽ **gõ thêm** vào sau, không phải thay thế.

---

#### 1.2. Gõ chậm như người thật

Đôi khi site có cơ chế detect bot dựa trên tốc độ gõ quá nhanh. Ta có thể **tự chia nhỏ chuỗi** và gõ từng ký tự, kèm delay ngắn.

> Lưu ý: vẫn **không dùng `Thread.Sleep` vô tội vạ cho toàn trang**, mà delay rất nhỏ, cục bộ từng ký tự thì vẫn chấp nhận được. Nếu muốn chuẩn hơn có thể dùng `Task.Delay().Wait()` hoặc cơ chế riêng, nhưng bản chất là giống nhau.

```csharp
using System.Threading;
using OpenQA.Selenium;

public static class TypingHelper
{
    public static void TypeSlowly(IWebElement element, string text, int delayMs = 100)
    {
        element.Clear();

        foreach (char c in text)
        {
            element.SendKeys(c.ToString());

            // Delay ngắn để giả lập người gõ
            Thread.Sleep(delayMs);
        }
    }
}
```

Sử dụng:

```csharp
var usernameInput = driver.FindElement(By.Id("username"));
TypingHelper.TypeSlowly(usernameInput, "my_username", 80); // 80ms mỗi ký tự
```

**Tại sao không dùng `Thread.Sleep` ở mức “chờ trang”?**

- `Thread.Sleep(5000)` cho cả chương trình là cách chờ **cứng**: trang chậm hơn thì lỗi, trang nhanh hơn thì lãng phí.
- Ta chỉ dùng delay nhỏ, cục bộ trong thao tác “giả lập typing” – không liên quan tới việc DOM đã load hay chưa.
- Để chờ element/trang, ta sẽ dùng **WebDriverWait** (ở PHẦN 5).

---

### 2. Click – thường, khi element bị che, click bằng JavaScript

#### 2.1. Click thường với `element.Click()`

```csharp
var loginButton = driver.FindElement(By.Id("btnLogin"));
loginButton.Click();
```

**Lưu ý bản chất:**

- Selenium sẽ:
  - Scroll element vào vùng nhìn thấy (nếu cần).
  - Gửi sự kiện click giống như người dùng.

---

#### 2.2. Click khi element bị che (overlapped)

Lỗi kinh điển:

- `ElementClickInterceptedException: element click intercepted...`

Nguyên nhân:

- Element bạn muốn click bị một element khác **đè lên** (overlay, popup, loading spinner…).

Ví dụ xử lý:

1. Đảm bảo **element thực sự clickable** bằng WebDriverWait.
2. Nếu vẫn bị lỗi, kiểm tra xem có popup / overlay, cần **đóng trước**.

Ví dụ dùng WebDriverWait:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class ClickWithWaitExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();
                driver.Navigate().GoToUrl("https://example.com");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // Chờ nút clickable
                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );

                loginButton.Click();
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

#### 2.3. Click bằng JavaScript khi Selenium Click bị lỗi

Trong một số trường hợp:

- `Click()` báo lỗi do overlay, do hiệu ứng, do bug UI.
- Nhưng thực tế bạn **biết chắc** đó là nút đúng và muốn “force click”.

Ta dùng JavaScript:

```csharp
IWebElement button = driver.FindElement(By.Id("btnLogin"));
IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
js.ExecuteScript("arguments[0].click();", button);
```

**TẠI SAO cẩn trọng với JS click?**

- JS click **bỏ qua một vài kiểm tra tự nhiên** của Selenium, có thể click được cả khi:
  - Nút không thực sự thấy được.
  - Bị che, vô hiệu hoá về mặt UI.
- Vì vậy:
  - Ưu tiên dùng `ElementToBeClickable` + `Click()` thường.
  - Chỉ dùng JS click khi hiểu rõ bối cảnh và chấp nhận rủi ro.

---

### 3. Lấy dữ liệu – GetText, GetAttribute

#### 3.1. `Text` / `GetAttribute("innerText")`

Ví dụ HTML:

```html
<div id="message">Xin chào, <b>user</b>!</div>
```

Đọc text:

```csharp
var msgDiv = driver.FindElement(By.Id("message"));

// Cách 1: dùng thuộc tính Text
string text1 = msgDiv.Text;

// Cách 2: dùng innerText
string text2 = msgDiv.GetAttribute("innerText");

Console.WriteLine("Text1: " + text1);
Console.WriteLine("Text2: " + text2);
```

Thông thường:

- `element.Text` đã đủ.
- `GetAttribute("innerText")` dùng khi bạn cần chính xác hơn, hoặc framework UI đặc biệt.

---

#### 3.2. `GetAttribute("value")` – đọc giá trị trong input

HTML:

```html
<input id="username" type="text" value="defaultUser" />
```

C#:

```csharp
var input = driver.FindElement(By.Id("username"));

// Lấy giá trị hiển thị
string currentValue = input.GetAttribute("value");

Console.WriteLine("Giá trị hiện tại của ô username: " + currentValue);
```

**Tại sao `Text` thường rỗng với input?**

- Vì nội dung của input nằm trong attribute `value`, không nằm trong text node.

---

#### 3.3. “Tại sao chỉ đọc được vài chữ?” – DOM chưa load / text load bằng JS

Trường hợp:

- Bạn `Console.WriteLine(element.Text)` nhưng:
  - Chỉ ra một phần text.
  - Hoặc rỗng.

Nguyên nhân có thể:

- Text được **load bất đồng bộ** bằng JavaScript sau khi DOM initial xong.
- Bạn log text **quá sớm**, trước khi JS render xong.

Giải pháp tư duy:

- Kiểm tra lại bằng Inspect:
  - Mở F12 → tab Elements → xem text **sau vài giây**.
- Dùng WebDriverWait:
  - Chờ đến khi text chứa một phần nào đó mong muốn.

Ví dụ:

```csharp
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

IWebElement msg = wait.Until(drv =>
{
    var el = drv.FindElement(By.Id("message"));
    if (!string.IsNullOrWhiteSpace(el.Text) && el.Text.Contains("Xin chào"))
    {
        return el;
    }
    return null!;
});

Console.WriteLine("Message đầy đủ: " + msg.Text);
```

Ở đây ta **tự viết điều kiện Wait** (lambda), sẽ được hệ thống hoá kỹ ở PHẦN 5 & 14.

---

### 4. Ví dụ nhỏ kết hợp: gõ, click, lấy dữ liệu

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class LoginAndReadMessage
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

                // Chờ ô username xuất hiện
                IWebElement usernameInput = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                usernameInput.Clear();
                usernameInput.SendKeys("testuser");

                // Chờ ô password
                IWebElement passwordInput = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                passwordInput.Clear();
                passwordInput.SendKeys("123456");

                // Chờ nút login clickable rồi click
                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );
                loginButton.Click();

                // Chờ message sau login xuất hiện
                IWebElement message = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("loginMessage"))
                );

                Console.WriteLine("Thông báo sau login: " + message.Text);

                Console.WriteLine("Hoàn thành demo. Nhấn Enter để thoát.");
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

**Tư duy quan trọng rút ra:**

- Với **mọi thao tác**:
  - Không chỉ “FindElement & làm luôn”.
  - Mà phải **chờ đúng trạng thái** (visible / clickable) bằng WebDriverWait.
- Việc **gõ + click** chỉ là thao tác cơ bản, giá trị thực nằm ở:
  - **Tìm đúng element** (PHẦN 3).
  - **Chờ đúng thời điểm** (PHẦN 5).

---

### 5. Lỗi thường gặp & cách suy nghĩ để sửa

#### 5.1. `ElementNotInteractableException`

- Thường gặp khi:
  - Element tồn tại trong DOM nhưng **chưa visible** (display: none / bị ẩn).
  - Bạn `SendKeys` hoặc `Click` quá sớm.

**Cách sửa:**

- Dùng WebDriverWait:
  - `ElementIsVisible` trước khi gõ.
  - `ElementToBeClickable` trước khi click.

---

#### 5.2. Click nhưng không có gì xảy ra

Nguyên nhân:

- Click sai nút (locator không đủ đặc trưng).
- Nút thật nằm trong `span` hoặc nằm trên một container khác.

**Cách kiểm tra:**

- Dùng DevTools → `Event Listeners` (tab Sources) xem click handler gắn trên element nào.
- Dùng `By.XPath("//button[.//span[text()='Đăng nhập']]")` nếu text nằm trong span.

---

#### 5.3. Đọc text nhưng luôn rỗng

Nguyên nhân:

- Đọc `Text` của input.
- DOM chưa update text (AJAX chậm).

**Sửa:**

- Dùng `GetAttribute("value")` với `input`.
- Dùng WebDriverWait chờ text thay đổi.

---

### 6. Tổng kết Phần 4

Bạn đã học:

- **Gõ chữ** với `SendKeys`, `Clear`, và cách gõ chậm như người.
- **Click** thường, xử lý khi element bị che, và khi nào nên dùng click bằng JavaScript.
- Cách **lấy dữ liệu**:
  - `Text` / `innerText` cho text hiển thị.
  - `GetAttribute("value")` cho input.
- Quan trọng: bắt đầu hình thành thói quen **kết hợp với WebDriverWait** để tránh thao tác khi DOM chưa sẵn sàng.

Phần tiếp theo (PHẦN 5) ta sẽ **đào rất sâu vào Wait**, giải thích vì sao `Thread.Sleep` là sai, và cách dùng `WebDriverWait` + tự viết điều kiện chờ chuyên nghiệp. 

