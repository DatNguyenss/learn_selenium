## PHẦN 3 – MẢNG & COLLECTION (LIST, DICTIONARY, LINQ CƠ BẢN)

Mục tiêu:

- Hiểu và dùng được:
  - Mảng 1 chiều, 2 chiều.
  - `string` & `char[]`.
  - `List<T>`, `Dictionary<TKey, TValue>`.
  - Các toán tử LINQ cơ bản: `Where`, `Select`, `OrderBy`.
- Bài tập:
  - Quản lý danh sách sinh viên.
  - Tìm max/min.
  - Sắp xếp.

---

### 1. Mảng (Array)

#### 1.1. Mảng 1 chiều

Khai báo & khởi tạo:

```csharp
int[] numbers = new int[5];          // mảng 5 phần tử, mặc định 0
int[] scores = { 5, 7, 9, 10, 8 };  // khởi tạo trực tiếp
```

Truy cập phần tử (index bắt đầu từ 0):

```csharp
int first = scores[0];      // 5
int last = scores[4];       // 8

scores[1] = 8;              // sửa phần tử thứ 2
```

Duyệt mảng:

```csharp
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"scores[{i}] = {scores[i]}");
}
```

Hoặc dùng `foreach`:

```csharp
foreach (int s in scores)
{
    Console.WriteLine(s);
}
```

---

#### 1.2. Mảng 2 chiều

Khai báo:

```csharp
int[,] matrix = new int[2, 3]; // 2 hàng, 3 cột

int[,] matrix2 =
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};
```

Truy cập:

```csharp
int x = matrix2[0, 1]; // hàng 0, cột 1 -> 2
```

Duyệt:

```csharp
for (int i = 0; i < matrix2.GetLength(0); i++)    // số hàng
{
    for (int j = 0; j < matrix2.GetLength(1); j++) // số cột
    {
        Console.Write(matrix2[i, j] + " ");
    }
    Console.WriteLine();
}
```

---

### 2. `string` & `char[]`

#### 2.1. `string` là immutable

- `string` trong C# là **bất biến** (immutable):
  - Khi bạn “sửa” string, thực chất là tạo string mới.

Ví dụ:

```csharp
string s = "Hello";
s += " World"; // tạo string mới "Hello World"
```

#### 2.2. Chuyển giữa `string` và `char[]`

```csharp
string s = "abc";
char[] chars = s.ToCharArray();

chars[0] = 'A';

string s2 = new string(chars); // "Abc"
```

Có thể dùng để:

- Xử lý từng ký tự (ví dụ: đảo chuỗi, mã hoá đơn giản).

Ví dụ đảo chuỗi:

```csharp
static string ReverseString(string input)
{
    char[] arr = input.ToCharArray();
    Array.Reverse(arr);
    return new string(arr);
}
```

---

### 3. `List<T>` – danh sách động

`List<T>` là **mảng động**:

- Có thể thêm/xoá phần tử dễ dàng.

```csharp
using System.Collections.Generic;

List<int> numbers = new List<int>();

numbers.Add(10);
numbers.Add(20);
numbers.Add(30);

Console.WriteLine("Số phần tử: " + numbers.Count);

for (int i = 0; i < numbers.Count; i++)
{
    Console.WriteLine(numbers[i]);
}
```

Một số phương thức hữu ích:

- `Add(item)` – thêm 1 phần tử.
- `AddRange(collection)` – thêm nhiều phần tử.
- `Remove(item)` – xoá phần tử đầu tiên có giá trị đó.
- `RemoveAt(index)` – xoá theo vị trí.
- `Contains(item)` – kiểm tra tồn tại.

Ví dụ:

```csharp
if (numbers.Contains(20))
{
    Console.WriteLine("List có chứa 20");
}

numbers.Remove(20);       // xoá giá trị 20
numbers.RemoveAt(0);      // xoá phần tử đầu tiên
```

---

### 4. `Dictionary<TKey, TValue>` – ánh xạ key → value

`Dictionary<TKey, TValue>` giống như từ điển:

- **Key** là duy nhất.
- Truy cập value rất nhanh bằng key.

Ví dụ: lưu điểm của sinh viên theo mã số:

```csharp
using System.Collections.Generic;

Dictionary<string, double> studentScores = new Dictionary<string, double>();

studentScores["SV001"] = 8.5;
studentScores["SV002"] = 7.0;

// Truy cập
double score = studentScores["SV001"];
Console.WriteLine("Điểm SV001: " + score);
```

Kiểm tra tồn tại key:

```csharp
if (studentScores.ContainsKey("SV003"))
{
    Console.WriteLine(studentScores["SV003"]);
}
else
{
    Console.WriteLine("Không có sinh viên SV003");
}
```

Duyệt Dictionary:

```csharp
foreach (var kvp in studentScores)
{
    Console.WriteLine($"Mã: {kvp.Key}, Điểm: {kvp.Value}");
}
```

---

### 5. LINQ cơ bản (`Where`, `Select`, `OrderBy`)

LINQ (Language Integrated Query):

- Cho phép bạn **truy vấn collection** (List, array, …) theo kiểu “giống SQL”.
- Thường dùng namespace:

```csharp
using System.Linq;
```

Giả sử:

```csharp
List<int> numbers = new List<int> { 1, 5, 2, 9, 4, 7 };
```

#### 5.1. `Where` – lọc

```csharp
var evenNumbers = numbers.Where(n => n % 2 == 0);

foreach (int n in evenNumbers)
{
    Console.WriteLine(n); // in ra số chẵn: 2, 4
}
```

Biểu thức `n => n % 2 == 0` là **lambda**:

- Hiểu đơn giản: “với mỗi `n`, điều kiện là `n % 2 == 0`”.

---

#### 5.2. `Select` – biến đổi

```csharp
var squares = numbers.Select(n => n * 2);

foreach (int n in squares)
{
    Console.WriteLine(n); // 2, 10, 4, 18, 8, 14
}
```

---

#### 5.3. `OrderBy` – sắp xếp

```csharp
var sortedAsc = numbers.OrderBy(n => n);      // tăng dần
var sortedDesc = numbers.OrderByDescending(n => n); // giảm dần
```

Ví dụ đầy đủ:

```csharp
var result = numbers
    .Where(n => n > 3)           // Lọc > 3
    .OrderByDescending(n => n);  // Sắp xếp giảm dần

foreach (int n in result)
{
    Console.WriteLine(n);
}
```

---

### 6. Bài tập gợi ý

#### Bài 1 – Quản lý danh sách sinh viên (List)

Tạo class đơn giản:

```csharp
class Student
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public double Score { get; set; }
}
```

Trong `Main`:

1. Tạo `List<Student> students`.
2. Nhập thông tin n sinh viên.
3. In danh sách.
4. Tìm và in:
   - Sinh viên có điểm cao nhấ
   - t.
   - Sinh viên có điểm thấp nhất.
5. Dùng LINQ để:
   - Lọc sinh viên `Score >= 8`.
   - Sắp xếp sinh viên theo `Score` giảm dần.

---

#### Bài 2 – Tìm max/min trong mảng

Viết hàm:

```csharp
static int FindMax(int[] arr)
static int FindMin(int[] arr)
```

Tự không dùng `LINQ`, sau đó:

- Viết lại bằng LINQ:

```csharp
int max = arr.Max();
int min = arr.Min();
```

So sánh cách làm: hiểu bản chất trước, rồi dùng LINQ để **rút gọn code**.

---

#### Bài 3 – Sắp xếp danh sách số nguyên

1. Nhập `n`, rồi nhập `n` số nguyên vào `List<int>`.
2. Viết:
   - Hàm tự sắp xếp tăng dần (bubble sort hoặc selection sort).
   - Sử dụng `list.Sort()` để so sánh.
3. In kết quả.

Mục tiêu:

- Hiểu **bản chất sắp xếp**, chứ không chỉ gọi `Sort`.

---

### 7. Tổng kết PHẦN 3

Bạn đã:

- Nắm:
  - Mảng 1D, 2D.
  - Sử dụng `string` & `char[]`.
  - `List<T>`, `Dictionary<TKey, TValue>`.
  - LINQ cơ bản: `Where`, `Select`, `OrderBy`.
- Thực hành:
  - Quản lý danh sách sinh viên.
  - Tìm max/min & sắp xếp.

Đây là nền **rất quan trọng** để:

- Sang PHẦN 4 – OOP (Class, Object, Inheritance, Interface…).
- Và sau này làm việc với **collection** phức tạp (khi viết app thật & Selenium).
