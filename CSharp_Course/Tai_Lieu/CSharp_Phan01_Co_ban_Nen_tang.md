## PHẦN 1 – C# CƠ BẢN (NỀN TẢNG BẮT BUỘC)

Mục tiêu:

- Hiểu và dùng được:
  - Biến, kiểu dữ liệu cơ bản.
  - Toán tử số học, so sánh, logic.
  - Cấu trúc điều khiển (`if/else`, `switch`, `for`, `while`, `do-while`).
  - Nhập/xuất Console (`WriteLine`, `ReadLine`, parse).
- Làm được các bài tập:
  - Máy tính đơn giản.
  - Kiểm tra số nguyên tố.
  - In bảng cửu chương.

---

### 1. Biến & kiểu dữ liệu

#### 1.1. Biến là gì?

- **Biến** (variable) là một **ô nhớ có tên** dùng để lưu giá trị.
- Cú pháp cơ bản:

```csharp
<kiểu_dữ_liệu> <tên_biến> = <giá_trị_khởi_tạo>;
```

Ví dụ:

```csharp
int age = 25;
double salary = 1234.56;
bool isStudent = true;
char grade = 'A';
string name = "Nguyen Van A";
```

---

#### 1.2. Các kiểu dữ liệu cơ bản

- **Số nguyên**:
  - `int`: thường dùng nhất (32-bit).
  - Ví dụ: `int x = 10;`

- **Số thực**:
  - `double`: độ chính xác cao (double-precision).
  - `float`: nhẹ hơn, cần hậu tố `f`.

  ```csharp
  double pi = 3.14159;
  float rate = 1.5f;
  ```

- **Ký tự**:
  - `char`: 1 ký tự, dùng `' '`.
  - Ví dụ: `char c = 'A';`

- **Logic**:
  - `bool`: `true` / `false`.
  - Ví dụ: `bool isActive = true;`

- **Chuỗi**:
  - `string`: chuỗi ký tự, dùng `" "`.
  - Ví dụ: `string message = "Hello C#";`

---

#### 1.3. `var` vs kiểu tường minh

- **Kiểu tường minh**:

  ```csharp
  int age = 20;
  string name = "Anh";
  ```

- **`var`**:
  - Từ khoá để **compiler tự suy ra kiểu** từ giá trị gán ban đầu.

  ```csharp
  var age = 20;          // compiler hiểu là int
  var name = "Anh";      // compiler hiểu là string
  var price = 10.5;      // compiler hiểu là double
  ```

**Lưu ý quan trọng:**

- `var` **không phải** kiểu dữ liệu động như `var` trong JavaScript.
- Kiểu của biến vẫn **cố định** sau khi khai báo.

Ví dụ lỗi:

```csharp
var x = 10;      // x là int
// x = "abc";    // LỖI: không thể gán string cho int
```

**Khi nào nên dùng `var`?**

- Khi kiểu dài, khó viết (ví dụ: `Dictionary<string, List<int>>`).
- Khi nhìn vào giá trị gán là đã rõ kiểu.

Khi mới học:

- Nên ưu tiên viết **kiểu tường minh** cho dễ đọc.

---

#### 1.4. Ép kiểu (casting)

- **Implicit cast (ngầm định)**:
  - Từ kiểu **nhỏ → lớn** (an toàn).

  ```csharp
  int x = 10;
  double y = x;  // OK, int → double
  ```

- **Explicit cast (tường minh)**:
  - Từ kiểu **lớn → nhỏ** (có thể mất dữ liệu).

  ```csharp
  double a = 3.7;
  int b = (int)a; // b = 3, mất phần thập phân
  ```

---

### 2. Toán tử

#### 2.1. Toán tử số học

- `+`, `-`, `*`, `/`, `%`

```csharp
int a = 10;
int b = 3;

int sum = a + b;        // 13
int diff = a - b;       // 7
int mul = a * b;        // 30
int div = a / b;        // 3 (chia nguyên)
int mod = a % b;        // 1 (phần dư)
```

Nếu muốn chia ra số thực:

```csharp
double result = (double)a / b; // 3.3333...
```

---

#### 2.2. `++` và `--`

- `++` tăng 1.
- `--` giảm 1.

```csharp
int x = 5;
x++;       // x = 6
--x;       // x = 5
```

**Prefix vs Postfix:**

```csharp
int a = 5;
int b = a++;   // b = 5, a = 6

int c = 5;
int d = ++c;   // c = 6, d = 6
```

---

#### 2.3. Toán tử so sánh

- `==` : bằng
- `!=` : khác
- `>`  : lớn hơn
- `<`  : nhỏ hơn
- `>=` : lớn hơn hoặc bằng
- `<=` : nhỏ hơn hoặc bằng

```csharp
int x = 10;
int y = 20;

bool r1 = x == y;   // false
bool r2 = x != y;   // true
bool r3 = x > y;    // false
bool r4 = x < y;    // true
```

---

#### 2.4. Toán tử logic

- `&&` : AND
- `||` : OR
- `!`  : NOT

```csharp
bool a = true;
bool b = false;

bool r1 = a && b;   // false
bool r2 = a || b;   // true
bool r3 = !a;       // false
```

Ví dụ:

```csharp
int age = 20;
bool isStudent = true;

bool discount = (age < 25) && isStudent; // true nếu dưới 25 tuổi và là sinh viên
```

---

### 3. Cấu trúc điều khiển

#### 3.1. `if / else`

```csharp
int age = 18;

if (age >= 18)
{
    Console.WriteLine("Đủ 18 tuổi");
}
else
{
    Console.WriteLine("Chưa đủ 18 tuổi");
}
```

Đa nhánh:

```csharp
int score = 85;

if (score >= 90)
{
    Console.WriteLine("Giỏi");
}
else if (score >= 75)
{
    Console.WriteLine("Khá");
}
else if (score >= 50)
{
    Console.WriteLine("Trung bình");
}
else
{
    Console.WriteLine("Yếu");
}
```

---

#### 3.2. `switch`

```csharp
int day = 3;

switch (day)
{
    case 1:
        Console.WriteLine("Thứ hai");
        break;
    case 2:
        Console.WriteLine("Thứ ba");
        break;
    case 3:
        Console.WriteLine("Thứ tư");
        break;
    default:
        Console.WriteLine("Ngày khác");
        break;
}
```

Lưu ý:

- Phải có `break` nếu không muốn “rơi xuống” case tiếp theo.

---

#### 3.3. Vòng lặp `for`, `while`, `do-while`

**`for`** – biết trước số lần lặp:

```csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine("i = " + i);
}
```

**`while`** – lặp khi điều kiện còn đúng:

```csharp
int i = 0;
while (i < 5)
{
    Console.WriteLine("i = " + i);
    i++;
}
```

**`do-while`** – chạy ít nhất 1 lần, rồi mới kiểm tra:

```csharp
int x = 0;
do
{
    Console.WriteLine("x = " + x);
    x++;
} while (x < 5);
```

---

#### 3.4. `break` và `continue`

- `break`: thoát hẳn khỏi vòng lặp.
- `continue`: bỏ qua lần lặp hiện tại, nhảy sang lần tiếp theo.

Ví dụ:

```csharp
for (int i = 1; i <= 10; i++)
{
    if (i == 5)
        continue; // bỏ qua khi i = 5

    if (i == 8)
        break;    // dừng khi i = 8

    Console.WriteLine(i);
}
```

---

### 4. Nhập xuất Console

#### 4.1. `Console.WriteLine` và `Console.Write`

- `WriteLine`: in và xuống dòng.
- `Write`: in nhưng **không xuống dòng**.

```csharp
Console.Write("Nhập tên: ");
string name = Console.ReadLine() ?? "";
Console.WriteLine("Xin chào, " + name);
```

Format chuỗi:

```csharp
int age = 20;
Console.WriteLine("Tên: {0}, Tuổi: {1}", name, age);
Console.WriteLine($"Tên: {name}, Tuổi: {age}");
```

---

#### 4.2. `Console.ReadLine` và parse dữ liệu

`ReadLine` luôn trả về **string** (hoặc null nếu không có).

Muốn chuyển sang `int`, `double`:

- Dùng `int.Parse`, `double.Parse`.

```csharp
Console.Write("Nhập tuổi: ");
string input = Console.ReadLine() ?? "0";
int age = int.Parse(input);
Console.WriteLine("Tuổi của bạn là: " + age);
```

An toàn hơn:

- Dùng `int.TryParse` để tránh crash nếu nhập sai.

```csharp
Console.Write("Nhập số nguyên: ");
string input = Console.ReadLine() ?? "";

if (int.TryParse(input, out int number))
{
    Console.WriteLine("Bạn đã nhập: " + number);
}
else
{
    Console.WriteLine("Giá trị không phải số nguyên hợp lệ.");
}
```

---

### 5. BÀI TẬP PHẦN 1

#### Bài 1 – Máy tính đơn giản

**Yêu cầu:**

- Viết chương trình:
  - Nhập 2 số `a`, `b` từ bàn phím.
  - Nhập 1 toán tử: `+`, `-`, `*`, `/`.
  - In ra kết quả `a (op) b`.

**Gợi ý:**

- Dùng `switch` trên toán tử.
- Kiểm tra chia cho 0.

---

#### Bài 2 – Kiểm tra số nguyên tố

**Yêu cầu:**

- Nhập một số nguyên `n`.
- In ra:
  - “`n` là số nguyên tố” hoặc
  - “`n` không phải số nguyên tố”.

**Gợi ý:**

- Số nguyên tố:
  - Lớn hơn 1.
  - Không chia hết cho số nào trong [2, sqrt(n)].
- Dùng vòng lặp `for` để kiểm tra.

---

#### Bài 3 – In bảng cửu chương

**Yêu cầu:**

- In bảng cửu chương từ 1 đến 9.

Ví dụ:

```text
1 x 1 = 1
1 x 2 = 2
...
9 x 9 = 81
```

**Gợi ý:**

- Dùng hai vòng `for` lồng nhau:

```csharp
for (int i = 1; i <= 9; i++)
{
    for (int j = 1; j <= 9; j++)
    {
        Console.WriteLine($"{i} x {j} = {i * j}");
    }
    Console.WriteLine("----------------------");
}
```

---

### 6. Tổng kết PHẦN 1

Sau phần này, bạn cần:

- Vững:
  - Biến, kiểu dữ liệu cơ bản.
  - Các toán tử.
  - Cấu trúc điều khiển và vòng lặp.
  - Nhập/xuất Console, parse chuỗi thành số.
- Làm được:
  - Máy tính đơn giản.
  - Kiểm tra số nguyên tố.
  - In bảng cửu chương.

Đây là nền để sang **PHẦN 2 – HÀM & TƯ DUY LẬP TRÌNH**, nơi bạn sẽ học cách **chia nhỏ chương trình** thành nhiều hàm, viết code sạch, dễ hiểu và dễ debug. 

