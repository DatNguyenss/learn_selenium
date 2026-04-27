# Giải thích chi tiết `Program.cs`

File `Program.cs` là **điểm vào (entry point)** của tool. Nhiệm vụ chính:

- Đọc cấu hình từ `config.txt`
- Khởi tạo trình duyệt (có thể chạy headless)
- Thực hiện **Login** (có retry theo cấu hình)
- Sau khi login thành công, mở trang **Register/Form** và điền form mẫu
- Nếu có lỗi không xử lý được: **log lỗi + chụp screenshot**
- Luôn log “Tool chạy xong” khi kết thúc

---

## 1) Khai báo `using` và namespace

```csharp
using SeleniumCsharpBasics.Config;
using SeleniumCsharpBasics.Infrastructure;
using SeleniumCsharpBasics.Pages;
using SeleniumCsharpBasics.Utils;
```

Ý nghĩa:

- **`Config`**: lấy cấu hình runtime từ file text (ở đây là `SimpleConfig`)
- **`Infrastructure`**: quản lý vòng đời trình duyệt/driver (ở đây là `BrowserManager`)
- **`Pages`**: Page Object cho các màn hình như `LoginPage`, `FormPage`
- **`Utils`**: tiện ích như `Logger`, `ScreenshotHelper` (và có thể có `RetryHelper` ở nơi khác)

```csharp
namespace SeleniumCsharpBasics;
```

Đặt tất cả code trong namespace `SeleniumCsharpBasics`.

---

## 2) Class `Program` và hàm `Main`

```csharp
internal static class Program
{
    private static void Main(string[] args)
    {
        ...
    }
}
```

- **`internal`**: chỉ dùng trong assembly hiện tại.
- **`static class`**: class không tạo instance; phù hợp cho entry point.
- **`Main(string[] args)`**: hàm bắt đầu chạy chương trình.
- Biến `args` không dùng trong file này (có thể mở rộng sau để nhận tham số CLI).

---

## 3) Load cấu hình từ `config.txt`

```csharp
SimpleConfig.Load("config.txt");
```

Mục đích: đọc file `config.txt` để nạp các cặp key/value (ví dụ: `BASE_URL=...`, `HEADLESS=true`, ...).

**Lưu ý**:

- Nếu `config.txt` không tồn tại/không đọc được, tuỳ implement của `SimpleConfig` mà có thể throw exception hoặc bỏ qua. Phần `try/catch` bên dưới sẽ bắt lỗi runtime.

---

## 4) Lấy cấu hình và dựng URL cho từng chức năng

```csharp
var baseUrl = SimpleConfig.Get("BASE_URL", "https://example.com");
var loginUrl = $"{baseUrl.TrimEnd('/')}/login-demo";
var registerUrl = $"{baseUrl.TrimEnd('/')}/register-demo";
```

- **`BASE_URL`**: domain gốc của web cần test. Nếu không có trong config, dùng mặc định `https://example.com`.
- `TrimEnd('/')`: đảm bảo `baseUrl` **không bị dư dấu `/` cuối**, tránh tạo URL kiểu `https://site.com//login-demo`.
- `loginUrl`: endpoint `/login-demo`.
- `registerUrl`: endpoint `/register-demo`.

---

## 5) Lấy username/password (có default)

```csharp
var username = SimpleConfig.Get("USERNAME", "testuser");
var password = SimpleConfig.Get("PASSWORD", "123456");
```

Ý nghĩa:

- Nếu thiếu cấu hình, tool vẫn chạy được với user/pass mặc định.
- Trong thực tế, nên đặt giá trị thật trong `config.txt` để test đúng môi trường.

---

## 6) Cấu hình headless và số lần retry login

```csharp
var headless = SimpleConfig.GetBool("HEADLESS", false);
var maxLoginRetry = SimpleConfig.GetInt("MAX_LOGIN_RETRY", 2);
```

- **`HEADLESS`**:
  - `true`: chạy không mở UI trình duyệt (phù hợp CI).
  - `false`: mở UI để quan sát thao tác (phù hợp học/ debug).
- **`MAX_LOGIN_RETRY`**: số lần thử login tối đa. Mặc định 2.

---

## 7) Khởi tạo trình duyệt và quản lý vòng đời bằng `using`

```csharp
using var browser = new BrowserManager(headless: headless);
```

Điểm quan trọng:

- `BrowserManager` giữ `Driver` (WebDriver).
- `using var` đảm bảo khi thoát khỏi scope của `Main`, `Dispose()` sẽ được gọi, giúp **đóng trình duyệt/giải phóng tài nguyên**.

---

## 8) Khối `try/catch/finally`: chạy flow chính và xử lý lỗi

```csharp
try
{
   ...
}
catch (Exception ex)
{
   ...
}
finally
{
   ...
}
```

- **`try`**: chứa toàn bộ luồng automation.
- **`catch`**: bắt mọi exception chưa xử lý:
  - log lỗi
  - chụp screenshot để phục vụ điều tra
- **`finally`**: luôn chạy, dùng để log trạng thái kết thúc.

---

## 9) BƯỚC 1: Login với cơ chế retry

```csharp
Logger.Info("===== BƯỚC 1: LOGIN =====");

var loggedIn = false;
var loginMessage = string.Empty;
```

- `loggedIn`: cờ trạng thái đăng nhập.
- `loginMessage`: thông điệp trả về từ `LoginPage.Login(...)` để log/điều kiện dừng.

### Vòng lặp retry

```csharp
for (var attempt = 1; attempt <= maxLoginRetry && !loggedIn; attempt++)
{
    Logger.Info($"[LOGIN] Thử lần {attempt}/{maxLoginRetry}");

    browser.OpenUrl(loginUrl);
    var loginPage = new LoginPage(browser.Driver);
    loggedIn = loginPage.Login(username, password, out loginMessage);

    Logger.Info($"[LOGIN] Kết quả: {loginMessage}");

    if (!loggedIn)
    {
        if (loginMessage.Contains("Sai mật khẩu", StringComparison.OrdinalIgnoreCase))
        {
            Logger.Warn("[LOGIN] Sai mật khẩu, dừng retry.");
            break;
        }

        Thread.Sleep(2000);
    }
}
```

Giải thích theo thứ tự:

- Điều kiện vòng lặp: chạy tối đa `maxLoginRetry` lần **và** dừng sớm nếu `loggedIn == true`.
- Mỗi lần thử:
  - mở `loginUrl`
  - tạo `LoginPage` với `browser.Driver` (pattern Page Object)
  - gọi `Login(...)`:
    - trả về `bool` là **thành công/thất bại**
    - trả về `loginMessage` qua `out` để mô tả kết quả (ví dụ: thành công / sai mật khẩu / lỗi hệ thống / v.v.)
- Nếu login thất bại:
  - Nếu message có chứa “Sai mật khẩu” (không phân biệt hoa thường):
    - xem đây là lỗi “cứng” (không phải lỗi tạm thời), nên **dừng retry ngay** để tiết kiệm thời gian.
  - Ngược lại: `Thread.Sleep(2000)` chờ 2 giây rồi thử lại (mô phỏng backoff đơn giản).

### Check sau khi retry xong

```csharp
if (!loggedIn)
{
    Logger.Error("Không thể đăng nhập, kết thúc tool.");
    return;
}
```

Nếu vẫn thất bại sau khi retry:

- log lỗi
- `return;` kết thúc chương trình sớm (không làm bước điền form).

---

## 10) BƯỚC 2: Mở trang register và điền form

```csharp
Logger.Info("===== BƯỚC 2: ĐIỀN FORM =====");

browser.OpenUrl(registerUrl);
var formPage = new FormPage(browser.Driver);

formPage.FillBasicInfo("new_user_123", "new_user_123@example.com", "P@ssw0rd!");
formPage.SelectCountry("vn");
formPage.AcceptTerms();
formPage.Submit();

var formMessage = formPage.GetResultMessage();
Logger.Info("Kết quả điền form: " + formMessage);
```

Luồng thao tác:

- Mở `registerUrl`.
- Tạo `FormPage` theo Page Object.
- Gọi các hành động theo đúng thứ tự người dùng thường làm:
  - `FillBasicInfo(...)`: nhập username/email/password.
  - `SelectCountry("vn")`: chọn quốc gia (mã `"vn"`).
  - `AcceptTerms()`: tick điều khoản.
  - `Submit()`: gửi form.
- Đọc message kết quả bằng `GetResultMessage()` rồi log ra.

**Lưu ý**:

- Dữ liệu form đang “hard-code” trong code. Nếu muốn linh hoạt hơn, có thể chuyển các giá trị này vào `config.txt`.

---

## 11) Bắt lỗi, log và chụp screenshot

```csharp
catch (Exception ex)
{
    Logger.Error("Có lỗi xảy ra: " + ex);
    var ss = ScreenshotHelper.Save(browser.Driver, "unhandled");
    if (!string.IsNullOrWhiteSpace(ss))
        Logger.Info("Đã chụp screenshot: " + ss);
}
```

Khi có exception:

- `Logger.Error(...)`: ghi đầy đủ exception (thường gồm message + stacktrace).
- `ScreenshotHelper.Save(driver, "unhandled")`: chụp màn hình hiện tại:
  - `"unhandled"` là tiền tố/nhãn để phân biệt loại lỗi.
  - Hàm trả về đường dẫn file screenshot (hoặc chuỗi rỗng/null nếu không chụp được).
- Nếu có đường dẫn hợp lệ, log đường dẫn để dễ mở ra xem.

---

## 12) `finally`: log trạng thái kết thúc

```csharp
finally
{
    Logger.Info("Tool chạy xong.");
}
```

Đảm bảo luôn có log kết thúc, kể cả khi:

- login fail và `return;`
- hoặc gặp exception
- hoặc chạy thành công toàn bộ flow

---

## 13) Gợi ý cấu trúc `config.txt` (tham khảo)

Bạn có thể tạo file `config.txt` (cùng thư mục chạy tool) theo kiểu key/value, ví dụ:

```text
BASE_URL=https://your-site.com
USERNAME=testuser
PASSWORD=123456
HEADLESS=false
MAX_LOGIN_RETRY=2
```

Tuỳ vào `SimpleConfig` parse như thế nào, nhưng thông thường format như trên là dễ dùng nhất.

---

## 14) Những điểm đáng chú ý để cải thiện (nếu muốn)

- **Tách dữ liệu form ra cấu hình**: tránh hard-code `new_user_123`, email, password.
- **Backoff “mềm” hơn**: thay `Thread.Sleep(2000)` bằng retry có exponential backoff (nếu dự án dùng `RetryHelper`).
- **Điều kiện dừng retry**: hiện tại chỉ dừng sớm nếu message chứa “Sai mật khẩu”; có thể thêm các trường hợp khác như “Tài khoản bị khoá”, “Không tồn tại”, v.v.

