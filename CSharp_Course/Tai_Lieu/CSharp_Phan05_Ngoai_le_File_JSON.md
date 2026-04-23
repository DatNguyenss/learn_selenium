## PHẦN 5 – XỬ LÝ NGOẠI LỆ & FILE, JSON

Mục tiêu:

- Hiểu:
  - `try / catch / finally`.
  - Custom Exception.
  - Đọc/ghi file bằng `File`, `StreamReader`, `StreamWriter`.
  - Serialize/Deserialize JSON với `System.Text.Json`.
- Bài tập:
  - Ghi dữ liệu ra file.
  - Load dữ liệu từ file khi chạy lại chương trình.

---

### 1. Ngoại lệ (Exception) & `try / catch / finally`

#### 1.1. Ngoại lệ là gì?

- Khi chương trình gặp lỗi **runtime** (chia cho 0, đọc file không tồn tại, parse sai...), C# ném ra **exception**.
- Nếu không xử lý → chương trình **crash**.

```csharp
int x = 10;
int y = 0;
int z = x / y; // ném DivideByZeroException
```

#### 1.2. Cấu trúc `try / catch`

```csharp
try
{
    // Code có thể gây lỗi
}
catch (Exception ex)
{
    // Xử lý lỗi
    Console.WriteLine("Có lỗi: " + ex.Message);
}
```

Ví dụ:

```csharp
try
{
    Console.Write("Nhập số nguyên: ");
    string input = Console.ReadLine() ?? "";
    int n = int.Parse(input);
    Console.WriteLine("Bạn nhập: " + n);
}
catch (FormatException ex)
{
    Console.WriteLine("Định dạng không phải số nguyên: " + ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("Lỗi khác: " + ex.Message);
}
```

#### 1.3. `finally`

- Khối `finally` **luôn được chạy**, dù có exception hay không.
- Dùng để:
  - Đóng file, giải phóng resource, đóng kết nối DB, v.v.

```csharp
try
{
    // ...
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    Console.WriteLine("Khối finally luôn chạy");
}
```

---

### 2. Custom Exception

Bạn có thể tạo **loại exception riêng** cho domain logic của mình.

Ví dụ custom exception cho tài khoản ngân hàng:

```csharp
using System;

class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal WithdrawAmount { get; }

    public InsufficientFundsException(decimal currentBalance, decimal withdrawAmount)
        : base($"Số dư {currentBalance} không đủ để rút {withdrawAmount}")
    {
        CurrentBalance = currentBalance;
        WithdrawAmount = withdrawAmount;
    }
}
```

Sử dụng trong class `BankAccount`:

```csharp
class BankAccount
{
    public decimal Balance { get; private set; }

    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
        {
            throw new InsufficientFundsException(Balance, amount);
        }

        Balance -= amount;
    }
}
```

Xử lý khi gọi:

```csharp
try
{
    account.Withdraw(1000m);
}
catch (InsufficientFundsException ex)
{
    Console.WriteLine("Lỗi rút tiền: " + ex.Message);
}
```

**Tư duy:**

- Custom exception giúp:
  - Phân biệt lỗi domain riêng.
  - Dễ bắt & xử lý từng loại lỗi cụ thể.

---

### 3. Đọc/ghi file văn bản

Namespace thường dùng:

```csharp
using System.IO;
```

#### 3.1. Dùng `File` class (cách nhanh)

Ghi file:

```csharp
string path = "data.txt";
string content = "Xin chào file!";
File.WriteAllText(path, content);
```

Đọc file:

```csharp
string text = File.ReadAllText(path);
Console.WriteLine(text);
```

Ghi nhiều dòng:

```csharp
string[] lines = { "Dòng 1", "Dòng 2", "Dòng 3" };
File.WriteAllLines("lines.txt", lines);
```

Đọc từng dòng:

```csharp
string[] readLines = File.ReadAllLines("lines.txt");
foreach (var line in readLines)
{
    Console.WriteLine(line);
}
```

#### 3.2. Dùng `StreamWriter` / `StreamReader`

Ghi file:

```csharp
using (StreamWriter writer = new StreamWriter("log.txt", append: true))
{
    writer.WriteLine("Log lúc: " + DateTime.Now);
}
```

Đọc file:

```csharp
using (StreamReader reader = new StreamReader("log.txt"))
{
    string? line;
    while ((line = reader.ReadLine()) != null)
    {
        Console.WriteLine(line);
    }
}
```

**Tại sao dùng `using`?**

- Đảm bảo file được **đóng** đúng cách, kể cả khi có exception.

---

### 4. JSON với `System.Text.Json`

Namespace:

```csharp
using System.Text.Json;
```

Giả sử class:

```csharp
class Student
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public double Score { get; set; }
}
```

#### 4.1. Serialize (object → JSON)

```csharp
var student = new Student
{
    Id = "SV001",
    Name = "Nguyen Van A",
    Score = 8.5
};

var options = new JsonSerializerOptions
{
    WriteIndented = true // JSON đẹp, có xuống dòng, tab
};

string json = JsonSerializer.Serialize(student, options);
Console.WriteLine(json);

File.WriteAllText("student.json", json);
```

Kết quả JSON (ví dụ):

```json
{
  "Id": "SV001",
  "Name": "Nguyen Van A",
  "Score": 8.5
}
```

#### 4.2. Deserialize (JSON → object)

```csharp
string json = File.ReadAllText("student.json");
Student? st = JsonSerializer.Deserialize<Student>(json);

if (st != null)
{
    Console.WriteLine($"Id: {st.Id}, Name: {st.Name}, Score: {st.Score}");
}
```

#### 4.3. List & JSON

```csharp
List<Student> students = new List<Student>
{
    new Student { Id = "SV001", Name = "A", Score = 8.5 },
    new Student { Id = "SV002", Name = "B", Score = 7.0 }
};

string jsonList = JsonSerializer.Serialize(students, options);
File.WriteAllText("students.json", jsonList);
```

Đọc lại:

```csharp
string json2 = File.ReadAllText("students.json");
List<Student>? list = JsonSerializer.Deserialize<List<Student>>(json2);

if (list != null)
{
    foreach (var s in list)
    {
        Console.WriteLine($"{s.Id} - {s.Name} - {s.Score}");
    }
}
```

---

### 5. BÀI TẬP PHẦN 5

#### Bài 1 – Ghi dữ liệu ra file

**Yêu cầu:**

- Viết chương trình:
  - Nhập nhiều dòng text từ user (mỗi dòng là 1 chuỗi).
  - Kết thúc khi user nhập chuỗi rỗng.
  - Ghi tất cả các dòng vào file `notes.txt`.

Gợi ý:

- Dùng `List<string>` để lưu tạm.
- Dùng `File.WriteAllLines` để ghi file.

---

#### Bài 2 – Load dữ liệu từ file khi chạy lại

**Yêu cầu:**

- Dựa trên Bài 1:
  - Khi chương trình chạy lại, nếu `notes.txt` tồn tại:
    - Đọc lên và in ra màn hình toàn bộ nội dung cũ.
  - Sau đó cho phép user nhập thêm ghi chú và lưu tiếp.

**Mục tiêu:**

- Hiểu cách app **lưu state ra file** rồi **phục hồi khi chạy lại**.

---

#### Bài 3 – Lưu danh sách sinh viên vào JSON

**Yêu cầu:**

1. Dùng class `Student` ở trên.
2. Chương trình:
   - Nhập danh sách sinh viên từ Console.
   - Ghi vào file `students.json` (serialize List`<Student>`).
3. Khi chạy lại:
   - Nếu `students.json` tồn tại: đọc, in danh sách cũ.
   - Cho phép thêm sinh viên mới, rồi ghi lại file.

**Tư duy:**

- Thấy được mô hình đơn giản của việc:
  - **Lưu dữ liệu** (persist data) trên đĩa.
  - Dùng JSON làm **format trung gian**.

---

### 6. Tổng kết PHẦN 5

Bạn đã nắm:

- Xử lý ngoại lệ bằng `try / catch / finally`.
- Tạo custom exception cho logic riêng.
- Đọc/ghi file text bằng `File`, `StreamReader`, `StreamWriter`.
- Serialize/Deserialize object & List sang/ từ JSON.

Đây là nền để:

- Viết app **có lưu dữ liệu** (WinForms/WPF, Console).
- Log lỗi ra file (kết hợp với Selenium sau này).
