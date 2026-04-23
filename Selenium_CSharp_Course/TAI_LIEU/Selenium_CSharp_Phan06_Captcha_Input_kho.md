## PHẦN 6 – CAPTCHA & INPUT KHÓ

Trong thực tế viết tool / test tự động, captcha và các input “lạ” là chỗ thường bị kẹt.

> Lưu ý: ở đây ta **không** đi sâu vào giải captcha bằng AI / dịch vụ bên ngoài, mà tập trung vào **phân tích** & **xử lý captcha đơn giản dạng text** – đủ để bạn hiểu bản chất.

---

### 1. Phân tích captcha – các loại thường gặp

#### 1.1. Captcha dạng text thuần (hiển thị chữ rõ ràng)

Ví dụ HTML:

```html
<span id="captchaText">A7B9C</span>
<input type="text" id="captchaInput" placeholder="Nhập captcha" />
```

Đây là dạng **dễ nhất**:

- Captcha được render **thằng vào DOM** (hoặc DOM text).
- Bạn có thể dùng Selenium để:
  - Lấy `innerText` của `#captchaText`.
  - Gõ lại vào input.

---

#### 1.2. Captcha dạng ảnh (image)

Ví dụ:

```html
<img id="captchaImage" src="/captcha?token=123456" />
<input type="text" id="captchaInput" />
```

Đặc điểm:

- Nội dung captcha nằm trong **hình ảnh**, không phải text → Selenium **không đọc hiểu**.
- Muốn giải phải:
  - Download hình.
  - Gửi tới dịch vụ OCR / captcha solver.

Trong phạm vi giáo trình này:

- Ta **chỉ dừng ở mức phân tích** và demo việc **lưu ảnh** (nếu cần).

---

#### 1.3. Captcha server-side vs client-side

- **Captcha server-side thực**:
  - Mỗi lần load trang / submit, server kiểm tra giá trị gửi lên.
  - Gửi sai → báo lỗi.
  - Thường phải giải “xịn”.

- **Captcha client-side (giả vờ)**:
  - Đôi khi chỉ là text trong DOM, kiểm tra bằng JS đơn giản.
  - Có thể đọc được bằng Selenium.

**Tư duy:**

- Công việc đầu tiên là **Inspect Element** và quan sát:
  - Captcha là **text**, **ảnh**, hay vẽ trong **canvas**?
  - Có attribute / value nào ẩn chứa đáp án?

---

### 2. Bắt text captcha dạng đơn giản (DOM text)

Giả sử HTML:

```html
<div id="captchaContainer">
    <span id="captchaText">A7B9C</span>
    <input type="text" id="captchaInput" />
</div>
```

Ta có thể:

1. Dùng WebDriverWait chờ captcha xuất hiện.
2. Đọc `Text` hoặc `innerText`.
3. Gõ lại vào input rồi submit.

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class SimpleCaptchaExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/login-with-captcha");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // Chờ captcha text xuất hiện
                IWebElement captchaTextElement = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("captchaText"))
                );

                string captchaText = captchaTextElement.Text.Trim();
                Console.WriteLine("Captcha lấy được: " + captchaText);

                // Điền username / password như bình thường
                IWebElement username = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("username"))
                );
                username.SendKeys("testuser");

                IWebElement password = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("password"))
                );
                password.SendKeys("123456");

                // Điền captcha
                IWebElement captchaInput = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("captchaInput"))
                );
                captchaInput.SendKeys(captchaText);

                // Click login
                IWebElement loginButton = wait.Until(
                    ExpectedConditions.ElementToBeClickable(By.Id("btnLogin"))
                );
                loginButton.Click();

                Console.WriteLine("Đã submit form với captcha. Nhấn Enter để thoát.");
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

**Tại sao cách này hợp lệ?**

- Vì hệ thống captcha này **không bảo mật đúng nghĩa**:
  - Captcha hiển thị trực tiếp text trong DOM.
- Với automation chuyên nghiệp, ta chỉ **tuân theo logic hệ thống đang có**, không cố bẻ khoá.

---

### 3. Xử lý captcha dạng ảnh (mức độ khái niệm)

Giả sử HTML:

```html
<img id="captchaImage" src="/captcha?token=abc123" />
<input type="text" id="captchaInput" />
```

Selenium **không đọc được** chữ trong ảnh. Tuy nhiên, ta có thể:

1. Lưu ảnh captcha ra file.
2. Gửi ảnh đó tới 1 dịch vụ giải captcha (bên thứ 3).
3. Nhận về kết quả text → `SendKeys` vào input.

Ví dụ **chỉ lưu ảnh**, không gọi dịch vụ ngoài:

```csharp
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumCsharpBasics
{
    internal class CaptchaImageDownloadExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();

                driver.Navigate().GoToUrl("https://example.com/login-with-image-captcha");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // Tìm captcha image
                IWebElement captchaImage = wait.Until(
                    ExpectedConditions.ElementIsVisible(By.Id("captchaImage"))
                );

                // Chụp màn hình riêng element captcha
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "captcha_full.png");
                screenshot.SaveAsFile(fullPath, ScreenshotImageFormat.Png);

                Console.WriteLine("Đã chụp màn hình tổng thể (demo). Để thực tế hơn, cần cắt đúng vùng captcha.");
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

Trong thực tế:

- Để tách riêng vùng captcha, bạn phải:
  - Lấy toạ độ/size của element.
  - Cắt ảnh tương ứng.
- Sau đó dùng thư viện/AI bên ngoài giải mã.

> Phần này vượt ra ngoài phạm vi giáo trình cơ bản, nên ta dừng ở mức **hiểu cách kết nối**.

---

### 4. Input “khó” – trường hợp thường gặp

#### 4.1. Input được render bằng thư viện JS (React, Vue, Angular…)

Ví dụ:

```html
<input id="email" type="text" value="" />
```

Nhưng khi `SendKeys` trực tiếp:

```csharp
driver.FindElement(By.Id("email")).SendKeys("test@example.com");
```

Có khi:

- UI hiển thị đúng, nhưng **JS trong background không nhận event** → form submit coi như trống.

Giải pháp:

- Đảm bảo bạn:
  - Gửi **từng phím** bằng `SendKeys` (đừng set attribute value thô).
  - Nếu cần, gửi thêm các phím như `Tab`, `Enter` để trigger event blur/change.

Ví dụ:

```csharp
var emailInput = driver.FindElement(By.Id("email"));
emailInput.Clear();
emailInput.SendKeys("test@example.com");
emailInput.SendKeys(Keys.Tab); // Kích hoạt blur/change
```

---

#### 4.2. Input mask (định dạng số điện thoại, ngày tháng)

Ví dụ:

- Input điện thoại có mask: `(___) ___-____`.

Khi `SendKeys`, đôi khi:

- Bị lệch format.
- JS cố gắng sửa input giữa chừng.

Giải pháp:

- Gõ **đúng định dạng** theo cách người dùng làm.
- Nếu hệ thống phức tạp:
  - Có thể cần “thử gõ”, xem UI phản ứng ra sao rồi điều chỉnh.

---

#### 4.3. Input autocomplete / dropdown ẩn trong input

Trường hợp:

- Bạn gõ vào input, nó hiện ra list suggestion.
- Phải chọn 1 item từ list.

Cách xử lý điển hình:

1. `SendKeys` text vào input.
2. Dùng WebDriverWait chờ list suggestion xuất hiện.
3. Chọn item theo text.

```csharp
var cityInput = driver.FindElement(By.Id("city"));
cityInput.SendKeys("Ho Chi Minh");

var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

IWebElement suggestion = wait.Until(
    ExpectedConditions.ElementIsVisible(
        By.XPath("//ul[@id='city-suggestions']//li[contains(text(), 'Ho Chi Minh')]")
    )
);

suggestion.Click();
```

---

### 5. Lỗi thường gặp với captcha & input khó

#### 5.1. Cố giải captcha ảnh chỉ bằng Selenium

- Selenium **không có khả năng OCR**.
- Không thể đọc chữ từ ảnh (image, canvas).

**Bản chất:**

- Selenium là tool điều khiển trình duyệt, không phải engine nhận dạng hình ảnh.

Giải pháp:

- Nếu buộc phải giải:
  - Tích hợp dịch vụ giải captcha / thư viện OCR.
  - Hoặc mock/stub captcha trong môi trường test riêng (với quyền dev).

---

#### 5.2. Đọc captcha text quá sớm

- Captcha được tạo bằng JS sau khi load.
- Bạn gọi `FindElement` + đọc `Text` trước khi JS set nội dung.

**Sửa:**

- Dùng WebDriverWait chờ:

```csharp
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
IWebElement captcha = wait.Until(drv =>
{
    var el = drv.FindElement(By.Id("captchaText"));
    if (!string.IsNullOrWhiteSpace(el.Text))
        return el;
    return null!;
});
```

---

#### 5.3. Gõ vào input nhưng phía server vẫn nhận rỗng

Nguyên nhân:

- Framework JS đòi hỏi một số event (blur, change) mới cập nhật state.

**Sửa:**

- Sau khi `SendKeys`, thêm:

```csharp
input.SendKeys(Keys.Tab);
```

- Hoặc:
  - Click ra ngoài vùng khác.

---

### 6. Tổng kết Phần 6

Bạn đã:

- Phân biệt được:
  - **Captcha text** (DOM) – có thể đọc bằng Selenium.
  - **Captcha ảnh** – cần OCR/dịch vụ bên ngoài.
  - Captcha **server-side** vs **client-side**.
- Biết cách:
  - Lấy `innerText` captcha đơn giản.
  - Gõ lại vào input và submit form.
- Nắm khái niệm các **input khó**:
  - Render bằng JS framework.
  - Input mask, autocomplete.

Trong các phần tiếp theo (đặc biệt PHẦN 7 – LOGIN & FORM), ta sẽ kết hợp những kiến thức này để viết **luồng login tự động hoàn chỉnh**, có xử lý captcha đơn giản và báo lỗi khi đăng nhập sai. 

