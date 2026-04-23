## PHẦN 1 – NỀN TẢNG SELENIUM WEB DRIVER VỚI C#

### 1. Selenium là gì?

- **Selenium** là một bộ thư viện (framework) dùng để **tự động hóa thao tác trên trình duyệt web**.
- Nó cho phép bạn viết code (C#, Java, Python, …) để:
  - **Mở trình duyệt** (Chrome, Firefox, Edge…)
  - **Đi đến một URL**
  - **Tìm và tương tác với các phần tử web** (input, button, link,…)
  - **Đọc dữ liệu từ trang web**
  - **Kiểm thử (test) tự động** hoặc **tự động làm việc lặp đi lặp lại** (tự login, điền form, crawl data, v.v.)

**Khác gì so với tool auto click, auto macro thông thường?**

- **Tool auto click** (kiểu AutoHotkey, AutoIt, macro chuột):
  - Thường **click theo tọa độ màn hình (x,y)**.
  - Nếu bạn **di chuyển cửa sổ**, phóng to/thu nhỏ, đổi độ phân giải → script **hỏng ngay**.
  - Không “hiểu” cấu trúc website, chỉ “giả vờ” là chuột + bàn phím.

- **Selenium WebDriver**:
  - Làm việc trực tiếp với **DOM của trang web** (DOM = cấu trúc cây HTML).
  - Selenium “nhìn” thấy **Id, Name, Class, XPath…** của từng element.
  - Khi trang reload, layout thay đổi, nếu **Id / Name / XPath** vẫn đúng, script vẫn chạy.
  - Selenium **không click theo toạ độ**, mà **tìm đúng phần tử** rồi mới click.

👉 **TẠI SAO dùng Selenium cho automation web?**

- Ổn định, ít phụ thuộc vị trí màn hình.
- Dễ mở rộng, dễ bảo trì.
- Là nền tảng để học **Automation Testing chuyên nghiệp**, CI/CD, v.v.

---

### 2. Selenium WebDriver hoạt động thế nào với Chrome?

Chuỗi hoạt động (rút gọn):

1. Code C# của bạn gọi tới **Selenium WebDriver API**.
2. Selenium dùng **ChromeDriver** (một file .exe) để **gửi lệnh tới Chrome** theo chuẩn WebDriver.
3. Chrome nhận lệnh (ví dụ: “mở URL này”, “tìm element này”, “click vào đó”) và thực hiện.
4. Kết quả được trả ngược về WebDriver → code C#.

Hình dung đơn giản:

- **Bạn** ↔ (viết C#) ↔ **WebDriver** ↔ **ChromeDriver.exe** ↔ **Chrome Browser**

---

### 3. Kiến trúc cơ bản của Selenium

- **WebDriver**:
  - Là **API / interface** mà bạn dùng trong code C# (ví dụ `IWebDriver`, `IWebElement`).
  - Nó định nghĩa các hành vi: `Click`, `SendKeys`, `FindElement`, `Navigate()`, v.v.

- **ChromeDriver**:
  - Là **trình điều khiển riêng cho Chrome**.
  - Thường là một file thực thi (trước đây phải tự tải, nhưng với NuGet `Selenium.WebDriver.ChromeDriver` thì gói sẽ tự thêm).
  - Phiên bản ChromeDriver phải **tương thích** với version Chrome trên máy → đây là nguồn lỗi thường gặp.

- **DOM, HTML, CSS liên quan gì tới Selenium?**
  - **HTML**: Cấu trúc trang web (thẻ `input`, `button`, `a`, `div`…).
  - **DOM**: Cây đối tượng của trang (Document Object Model) – Selenium “nhìn” và “đụng” vào DOM.
  - **CSS**: Định dạng giao diện, nhưng **selector CSS** cũng là cách để Selenium **tìm element**.

👉 **TẠI SAO phải hiểu HTML/DOM/CSS?**

- 100% việc tìm element trong Selenium là dựa trên **DOM**.
- Không hiểu DOM thì **không thể viết XPath/CSS Selector tốt**, dẫn đến:
  - Tìm sai element.
  - Script dễ gãy khi UI thay đổi nhẹ.

---

### 4. Chuẩn bị môi trường C# + Selenium

Yêu cầu:

- Đã cài **.NET SDK** (hoặc Visual Studio / Rider / VS Code với C# plugin).
- Đã cài **Chrome** trên máy.

#### 4.1. Tạo project Console App C#

Nếu dùng **dotnet CLI**:

```bash
dotnet new console -n SeleniumCsharpBasics
cd SeleniumCsharpBasics
```

Nếu dùng **Visual Studio**:

- Tạo project mới → `Console App` (.NET 6/7/8 đều được).
- Đặt tên ví dụ: `SeleniumCsharpBasics`.

Giả sử ta có file chính: `Program.cs`.

---

### 5. Cài package Selenium qua NuGet

Cần 3 gói:

- **Selenium.WebDriver**
- **Selenium.WebDriver.ChromeDriver**
- **Selenium.Support**

Nếu dùng **dotnet CLI**:

```bash
dotnet add package Selenium.WebDriver
dotnet add package Selenium.WebDriver.ChromeDriver
dotnet add package Selenium.Support
```

Nếu dùng **Visual Studio – Manage NuGet Packages**:

- Chuột phải vào project → `Manage NuGet Packages…`
- Tab `Browse` → tìm:
  - `Selenium.WebDriver`
  - `Selenium.WebDriver.ChromeDriver`
  - `Selenium.Support`
- Chọn version mới nhất (hoặc đồng bộ với nhau) → Install.

---

### 6. Ví dụ C# tối thiểu: mở trình duyệt và đóng lại

Dưới đây là ví dụ **tối thiểu** để kiểm tra môi trường đã ok chưa.

File `Program.cs`:

```csharp
using OpenQA.Selenium;                  // Namespace chính của Selenium WebDriver
using OpenQA.Selenium.Chrome;          // Namespace của ChromeDriver

namespace SeleniumCsharpBasics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Khởi tạo ChromeOptions để cấu hình Chrome
            var options = new ChromeOptions();

            // 2. Ví dụ: Mở Chrome bình thường (có giao diện)
            // Nếu muốn ẩn (headless) sẽ học ở phần nâng cao

            // 3. Khởi tạo WebDriver với ChromeDriver
            IWebDriver driver = new ChromeDriver(options);

            // 4. Mở một URL để test (ví dụ trang Google)
            driver.Navigate().GoToUrl("https://www.google.com");

            // 5. Đợi vài giây để nhìn (tạm thời dùng Console.ReadLine cho dễ debug)
            Console.WriteLine("Trình duyệt đã mở. Nhấn Enter để đóng...");
            Console.ReadLine();

            // 6. Đóng toàn bộ trình duyệt
            driver.Quit();
        }
    }
}
```

#### Giải thích từng bước (tư duy, bản chất)

- `ChromeOptions`:
  - Là nơi bạn cấu hình Chrome (headless, tắt info bar, user-agent giả, v.v.).
  - Dù hiện tại bạn chưa cấu hình gì, vẫn nên quen tay tạo sẵn `options` vì sau này sẽ dùng rất nhiều.

- `IWebDriver driver = new ChromeDriver(options);`
  - `IWebDriver` là **interface chung** cho mọi loại trình duyệt (Chrome, Firefox…).
  - `ChromeDriver` là **cài đặt cụ thể** cho Chrome.
  - Tư duy: luôn code theo interface `IWebDriver` để sau này có thể switch qua browser khác dễ dàng.

- `Navigate().GoToUrl(...)`:
  - Gửi lệnh cho Chrome: “Đi đến URL này”.
  - Selenium **không tự chờ** cho trang tải xong hoàn toàn → sau này ta sẽ dùng **WebDriverWait**.

- `driver.Quit()`:
  - Đóng **toàn bộ** trình duyệt và session WebDriver.
  - Bắt buộc phải gọi, nếu không:
    - ChromeDriver.exe có thể vẫn còn chạy ngầm.
    - Có thể gây lỗi khi chạy lại nhiều lần.

---

### 7. Lỗi thường gặp khi cài package / khởi tạo WebDriver

#### 7.1. Lỗi không tìm thấy ChromeDriver / phiên bản không khớp

- Thông báo kiểu:
  - `session not created: This version of ChromeDriver only supports Chrome version XX`
  - Hay: `The chromedriver.exe file does not exist...`

**Nguyên nhân:**

- Version `ChromeDriver` trong gói `Selenium.WebDriver.ChromeDriver` **không khớp** với version Chrome đang cài trên máy.

**Cách sửa:**

- Kiểm tra version Chrome:
  - Mở Chrome → nhập `chrome://version` → xem version (vd: 120.x).
- Trong NuGet, chọn version `Selenium.WebDriver.ChromeDriver` tương ứng hoặc gần nhất.
- Hoặc update Chrome / update package cho phù hợp.

#### 7.2. Lỗi build do thiếu namespace

- Code không nhận `ChromeDriver`, `IWebDriver`, `By`, …

**Nguyên nhân:**

- Thiếu dòng `using` ở đầu file.

**Cách sửa:**

- Thêm:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
```

#### 7.3. Lỗi “file bị lock khi build” (sẽ nhắc lại ở phần lỗi nâng cao)

- Khi build báo không thể copy / xoá `chromedriver.exe` vì đang được sử dụng.

**Nguyên nhân gốc:**

- Bạn **không gọi `driver.Quit()`** → process chưa được giải phóng → lần build sau file bị lock.

**Cách xử lý cơ bản:**

- Luôn gọi `driver.Quit()` trong `finally` hoặc đảm bảo `Main` kết thúc đã dispose.
- Sau sẽ học cách viết **wrapper / helper** để luôn đóng driver an toàn.

---

### 8. Tư duy tổng kết Phần 1

Đến đây bạn cần nắm:

- **Selenium là thư viện điều khiển trình duyệt qua DOM, không phải auto click theo toạ độ.**
- **WebDriver** là API; **ChromeDriver** là “cầu nối” với Chrome.
- Biết cách:
  - Tạo project console C#.
  - Cài các package Selenium qua NuGet.
  - Viết code tối thiểu: mở Chrome → vào 1 trang → đóng lại.
- Nhận diện sơ bộ các lỗi thường gặp: sai version ChromeDriver, thiếu namespace, quên `Quit()`.

Phần tiếp theo (Phần 2) chúng ta sẽ đi sâu hơn vào:

- Cách **khởi tạo Chrome** một cách “đẹp” hơn (option ẩn/hiện, cấu hình).
- Sự khác nhau **rõ ràng** giữa `Close()` và `Quit()`.

