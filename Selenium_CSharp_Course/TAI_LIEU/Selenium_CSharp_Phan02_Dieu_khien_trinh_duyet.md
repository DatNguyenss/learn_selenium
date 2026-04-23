## PHẦN 2 – ĐIỀU KHIỂN TRÌNH DUYỆT VỚI SELENIUM C#

Trong phần này, ta tập trung vào:

- **Khởi tạo Chrome** với các `ChromeOptions` (ẩn/hiện trình duyệt).
- **Mở URL**.
- **Đóng trình duyệt** đúng cách với `Close()` vs `Quit()`.

---

### 1. Khởi tạo Chrome – ChromeOptions

#### 1.1. Ví dụ cơ bản: mở Chrome có giao diện

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics
{
    internal class BasicBrowserControl
    {
        static void Main(string[] args)
        {
            // 1. Tạo ChromeOptions để cấu hình Chrome
            var options = new ChromeOptions();

            // 2. (Tuỳ chọn) Thêm một số argument cơ bản
            // Tắt thông báo "Chrome is being controlled by automated test software"
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);

            // 3. Khởi tạo WebDriver với ChromeOptions
            IWebDriver driver = new ChromeDriver(options);

            // 4. Phóng to cửa sổ cho dễ quan sát
            driver.Manage().Window.Maximize();

            // 5. Mở URL mong muốn
            driver.Navigate().GoToUrl("https://www.google.com");

            Console.WriteLine("Đã mở Chrome đến trang Google. Nhấn Enter để thoát.");
            Console.ReadLine();

            // 6. Đóng toàn bộ trình duyệt
            driver.Quit();
        }
    }
}
```

#### Tại sao cần `ChromeOptions`?

- Cho phép:
  - **Chạy headless** (không giao diện).
  - **Fake user-agent**, cấu hình proxy, bật/tắt extension, v.v.
  - Tắt một số cảnh báo khó chịu.
- Ngay cả khi mới học, nên tập thói quen **khởi tạo driver thông qua `ChromeOptions`** để sau này mở rộng dễ.

---

### 2. Chạy Chrome ẩn (headless) – sẽ dùng nhiều khi viết tool

> Chạy headless là phần nâng cao hơn, nhưng giới thiệu sớm để bạn hiểu tư duy. Chi tiết hơn sẽ lặp lại ở PHẦN 10.

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics
{
    internal class HeadlessExample
    {
        static void Main(string[] args)
        {
            var options = new ChromeOptions();

            // Thêm argument để chạy không giao diện
            options.AddArgument("--headless=new"); // với Chrome mới, dùng --headless=new

            // (Khuyến nghị) Thiết lập kích thước cửa sổ, tránh một số layout bị khác
            options.AddArgument("--window-size=1920,1080");

            IWebDriver driver = new ChromeDriver(options);

            driver.Navigate().GoToUrl("https://www.google.com");

            Console.WriteLine("Đã mở Google ở chế độ headless. Nhấn Enter để đóng.");
            Console.ReadLine();

            driver.Quit();
        }
    }
}
```

**TẠI SAO headless quan trọng khi viết tool?**

- Khi chạy nhiều account / chạy trên server, **không cần và không muốn** hiển thị giao diện.
- Tiết kiệm tài nguyên, tránh người dùng nhìn thấy cửa sổ nhấp nháy.
- Nhưng: headless đôi khi cho **layout khác một chút**, cần chú ý khi debug.

---

### 3. Mở URL – tư duy đúng

```csharp
driver.Navigate().GoToUrl("https://example.com");
```

**Lưu ý bản chất:**

- Lệnh này **yêu cầu trình duyệt điều hướng**, nhưng:
  - Selenium **không chờ** tất cả AJAX, script động load xong.
  - Chỉ chờ một mức “document ready” nhất định.
- Do vậy:
  - Sau câu lệnh này, **không nên lập tức FindElement rồi thao tác** nếu trang có nhiều script load chậm.
  - Sau này ta sẽ dùng **WebDriverWait** để chờ một element “xuất hiện/visible/clickable” rồi mới thao tác.

---

### 4. Đóng trình duyệt – phân biệt `Close()` vs `Quit()`

Đây là phần **rất hay bị nhầm**.

#### 4.1. `driver.Close()`

- Đóng **tab hiện tại** đang active.
- **Không hủy session WebDriver** nếu vẫn còn tab/cửa sổ khác.
- Nếu chỉ có **1 tab duy nhất**:
  - `Close()` sẽ đóng tab đó.
  - Nhưng process WebDriver vẫn có thể còn sống.

#### 4.2. `driver.Quit()`

- Đóng **toàn bộ** cửa sổ/tabs do WebDriver mở.
- **Hủy session WebDriver**, giải phóng tài nguyên.
- Đây là cách an toàn để kết thúc một kịch bản automation.

---

### 5. Ví dụ minh họa `Close()` vs `Quit()`

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics
{
    internal class CloseVsQuitExample
    {
        static void Main(string[] args)
        {
            var options = new ChromeOptions();
            IWebDriver driver = new ChromeDriver(options);

            driver.Manage().Window.Maximize();

            // Mở trang đầu tiên
            driver.Navigate().GoToUrl("https://www.google.com");

            // Mở một tab mới (bằng JavaScript hoặc bằng shortcut)
            // Ở đây dùng JavaScript để mở tab mới đến trang Bing
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("window.open('https://www.bing.com', '_blank');");

            // Lúc này có 2 tab:
            //  - Tab 0: Google
            //  - Tab 1: Bing

            Console.WriteLine("Số lượng cửa sổ hiện tại: " + driver.WindowHandles.Count);

            // CHUYỂN sang tab thứ 2 (Bing)
            driver.SwitchTo().Window(driver.WindowHandles[1]);

            Console.WriteLine("Đang ở tab Bing. Nhấn Enter để CLOSE (đóng tab hiện tại)...");
            Console.ReadLine();

            // 1. Dùng Close: chỉ đóng tab hiện tại (Bing)
            driver.Close();

            Console.WriteLine("Đã Close tab Bing. Số lượng cửa sổ còn lại: " + driver.WindowHandles.Count);
            Console.WriteLine("Nhấn Enter để QUIT (đóng toàn bộ trình duyệt)...");
            Console.ReadLine();

            // 2. Dùng Quit: đóng toàn bộ
            driver.Quit();
        }
    }
}
```

#### Tại sao phải phân biệt rõ?

- Khi bạn viết tool phức tạp:
  - Có thể mở nhiều tab để làm nhiều nhiệm vụ.
  - Có khi cần đóng **một tab** nhưng giữ phiên làm việc.
  - Kết thúc toàn bộ tool → phải gọi `Quit()` để giải phóng mọi thứ.

- Nếu bạn **chỉ gọi `Close()` ở cuối chương trình**:
  - Dễ gây lỗi “file bị lock khi build”, “ChromeDriver vẫn chạy nền”.

**Quy tắc đơn giản:**

- Nếu **kết thúc toàn bộ tool/test** → dùng `driver.Quit()`.
- Nếu **chỉ đóng một tab/cửa sổ** → dùng `driver.Close()` rồi `SwitchTo()` lại tab còn lại.

---

### 6. Lỗi thường gặp khi điều khiển trình duyệt

#### 6.1. WebDriver chưa được dispose (quên `Quit()`)

- Triệu chứng:
  - Mở Task Manager thấy nhiều process `chromedriver.exe`, `chrome.exe`.
  - Lỗi khi build vì file bị lock.

**Cách sửa & TẠI SAO:**

- Luôn dùng `try/finally` hoặc `using` pattern để đảm bảo `Quit()` luôn chạy.

Ví dụ:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics
{
    internal class SafeQuitExample
    {
        static void Main(string[] args)
        {
            IWebDriver? driver = null;

            try
            {
                var options = new ChromeOptions();
                driver = new ChromeDriver(options);

                driver.Navigate().GoToUrl("https://www.google.com");

                // Thực hiện các thao tác ở đây...
                Console.WriteLine("Nhấn Enter để kết thúc...");
                Console.ReadLine();
            }
            finally
            {
                // Đảm bảo luôn Quit kể cả khi có exception
                driver?.Quit();
            }
        }
    }
}
```

#### 6.2. Sai đường dẫn / vấn đề phân quyền (hiếm hơn với NuGet)

- Nếu tự tải `chromedriver.exe` về, đặt sai chỗ hoặc không có quyền chạy:
  - Thông báo lỗi không tìm được driver hoặc không thể chạy file.

**Lý do:**

- Windows cần quyền execute file `.exe`.
- Thư mục phải tồn tại, đường dẫn phải chính xác.

**Khuyến nghị:**

- Khi mới học, **nên dùng NuGet `Selenium.WebDriver.ChromeDriver`** để khỏi lo vụ đường dẫn.

---

### 7. Tổng kết Phần 2 (Tư duy)

Sau phần này bạn cần nắm:

- Cách **khởi tạo Chrome** với `ChromeOptions`.
- Hiểu và biết dùng:
  - `driver.Navigate().GoToUrl(url)` để điều hướng.
  - `driver.Manage().Window.Maximize()` để phóng to cửa sổ.
- Phân biệt **rất rõ**:
  - `driver.Close()` – đóng **tab hiện tại**.
  - `driver.Quit()` – đóng **toàn bộ trình duyệt + hủy session**.
- Bắt đầu quen với việc bao driver trong `try/finally` để tránh rò rỉ process.

Phần tiếp theo (PHẦN 3) chúng ta sẽ đi vào **trọng tâm nhất của Selenium**:

- Tư duy Selenium “nhìn” website qua **DOM Tree**.
- Cách **Inspect Element**, hiểu `iframe`.
- Các **cách tìm element** (By.Id, By.Name, CssSelector, XPath, …) – nền tảng để sau này tự login, điền form, bắt captcha.

