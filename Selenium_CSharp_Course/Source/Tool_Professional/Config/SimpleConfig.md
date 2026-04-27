# Giải thích `SimpleConfig.cs`

File: `Config/SimpleConfig.cs`  
Namespace: `SeleniumCsharpBasics.Config`

## Mục đích

`SimpleConfig` là một lớp **static** dùng để đọc cấu hình từ một file text đơn giản (mặc định `config.txt`) theo dạng:

```
key=value
```

Sau khi load, bạn có thể lấy giá trị cấu hình theo key với các hàm:
- `Get(...)` (string)
- `GetInt(...)` (int)
- `GetBool(...)` (bool)

## Cấu trúc tổng quan

```3:37:Config/SimpleConfig.cs
public static class SimpleConfig
{
    private static readonly Dictionary<string, string> Settings = new(StringComparer.OrdinalIgnoreCase);

    public static void Load(string path = "config.txt") { /* ... */ }
    public static string Get(string key, string defaultValue = "") => /* ... */;
    public static int GetInt(string key, int defaultValue) => /* ... */;
    public static bool GetBool(string key, bool defaultValue) => /* ... */;
}
```

## Giải thích chi tiết từng phần

### 1) Biến lưu cấu hình: `Settings`

```5:5:Config/SimpleConfig.cs
private static readonly Dictionary<string, string> Settings = new(StringComparer.OrdinalIgnoreCase);
```

- **Kiểu dữ liệu**: `Dictionary<string, string>` (lưu theo cặp `key -> value`).
- **`StringComparer.OrdinalIgnoreCase`**: key **không phân biệt hoa/thường**.
  - Ví dụ: `browser`, `Browser`, `BROWSER` đều được xem là cùng một key.
- **`readonly`**: tham chiếu dictionary không thay đổi (nhưng nội dung bên trong vẫn có thể `Clear`, thêm/sửa phần tử).

### 2) Hàm `Load(path)`

```7:27:Config/SimpleConfig.cs
public static void Load(string path = "config.txt")
{
    Settings.Clear();

    if (!File.Exists(path))
        return;

    var lines = File.ReadAllLines(path);
    foreach (var raw in lines)
    {
        var line = raw.Trim();
        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
            continue;

        var parts = line.Split('=', 2);
        if (parts.Length == 2)
        {
            Settings[parts[0].Trim()] = parts[1].Trim();
        }
    }
}
```

Hàm này thực hiện:

- **Bước 1: Xóa cấu hình cũ**
  - `Settings.Clear();`
  - Ý nghĩa: mỗi lần gọi `Load` sẽ load lại từ đầu, không giữ dữ liệu cũ.

- **Bước 2: Nếu file không tồn tại thì thoát**
  - `if (!File.Exists(path)) return;`
  - Không ném exception, chương trình vẫn chạy; cấu hình sẽ rỗng và các hàm `Get...` sẽ trả default.

- **Bước 3: Đọc toàn bộ dòng**
  - `File.ReadAllLines(path)` đọc toàn bộ file vào mảng string.

- **Bước 4: Duyệt từng dòng và xử lý**
  - `Trim()` để bỏ khoảng trắng đầu/cuối.
  - Bỏ qua:
    - dòng trống / toàn khoảng trắng (`string.IsNullOrWhiteSpace`)
    - dòng comment bắt đầu bằng `#` (`line.StartsWith("#")`)

- **Bước 5: Tách `key=value`**
  - `line.Split('=', 2)`:
    - tách tối đa **2 phần** (key và phần còn lại là value)
    - hữu ích khi value có chứa dấu `=` (ví dụ token/connection string), vì nó sẽ **không bị tách vụn**.
  - Nếu tách được đúng 2 phần:
    - `Settings[key] = value` (nếu key đã tồn tại thì **ghi đè**).
    - Có `Trim()` cho cả key và value.

### 3) Hàm `Get(key, defaultValue)`

```29:30:Config/SimpleConfig.cs
public static string Get(string key, string defaultValue = "")
    => Settings.TryGetValue(key, out var value) ? value : defaultValue;
```

- Dùng `TryGetValue` để tránh exception khi key không tồn tại.
- Nếu không có key: trả về `defaultValue` (mặc định là chuỗi rỗng `""`).

### 4) Hàm `GetInt(key, defaultValue)`

```32:33:Config/SimpleConfig.cs
public static int GetInt(string key, int defaultValue)
    => int.TryParse(Get(key), out var v) ? v : defaultValue;
```

- Lấy string bằng `Get(key)` rồi parse sang `int`.
- Nếu parse thất bại (key không có, hoặc value không phải số): trả về `defaultValue`.

Lưu ý:
- `int.TryParse` phụ thuộc format số chuẩn (ví dụ `"10"` ok, `"10.5"` fail).

### 5) Hàm `GetBool(key, defaultValue)`

```35:36:Config/SimpleConfig.cs
public static bool GetBool(string key, bool defaultValue)
    => bool.TryParse(Get(key), out var v) ? v : defaultValue;
```

- `bool.TryParse` chỉ parse tốt với `"true"`/`"false"` (không phân biệt hoa/thường).
- Các dạng như `1/0`, `yes/no` sẽ **không parse** và sẽ trả default.

## Format `config.txt` khuyến nghị

Ví dụ file `config.txt`:

```txt
# Cấu hình chạy test
browser=chrome
baseUrl=https://example.com
timeoutSeconds=20
headless=false
```

## Cách sử dụng trong code

Ví dụ:

```csharp
using SeleniumCsharpBasics.Config;

SimpleConfig.Load(); // đọc config.txt ở thư mục chạy chương trình

var browser = SimpleConfig.Get("browser", "chrome");
var baseUrl = SimpleConfig.Get("baseUrl", "https://google.com");
var timeout = SimpleConfig.GetInt("timeoutSeconds", 15);
var headless = SimpleConfig.GetBool("headless", false);
```

Nếu file nằm chỗ khác:

```csharp
SimpleConfig.Load(@"D:\path\to\config.txt");
```

## Hành vi quan trọng / góc cạnh (edge cases)

- **Trùng key**: dòng xuất hiện sau sẽ **ghi đè** giá trị trước.
- **Dòng không đúng định dạng**:
  - không có dấu `=` hoặc tách không đủ 2 phần → bị bỏ qua (không báo lỗi).
- **Comment chỉ hỗ trợ `#` ở đầu dòng**:
  - `key=value #comment` vẫn coi `#comment` là một phần của value.
- **Key không phân biệt hoa/thường** nhờ `StringComparer.OrdinalIgnoreCase`.
- **Không thread-safe**:
  - Nếu nhiều thread vừa `Load()` vừa `Get()` có thể gặp race condition. (Nếu dự án không chạy đa luồng phần config thì không sao.)

