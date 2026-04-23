## PHẦN 2 – HÀM (METHOD) & TƯ DUY LẬP TRÌNH

Mục tiêu:

- Hiểu và dùng được:
  - Hàm `void` / hàm có `return`.
  - Tham số, `ref`, `out`, overload.
  - Phạm vi biến (scope) & vòng đời biến.
  - Debug cơ bản trong Visual Studio.
- Biết cách:
  - Tách chương trình lớn thành nhiều hàm nhỏ.
  - Viết hàm xử lý mảng.

---

### 1. Hàm (Method) trong C#

#### 1.1. Hàm là gì?

- **Hàm** (method) là **khối code có tên**, thực hiện một nhiệm vụ cụ thể.
- Bạn có thể **gọi lại nhiều lần** với tham số khác nhau.

Lợi ích:

- Giảm lặp code.
- Dễ đọc, dễ bảo trì.
- Tập trung xử lý một nhiệm vụ ở một chỗ.

---

#### 1.2. Cú pháp hàm cơ bản

```csharp
<kiểu_trả_về> <tên_hàm>(<danh_sách_tham_số>)
{
    // Thân hàm
    // ...
    // return <giá_trị>; (nếu không phải void)
}
```

Ví dụ hàm không trả về (`void`):

```csharp
static void Hello()
{
    Console.WriteLine("Xin chào từ hàm Hello!");
}
```

Gọi hàm:

```csharp
Hello();
```

Ví dụ hàm trả về giá trị:

```csharp
static int Add(int a, int b)
{
    int sum = a + b;
    return sum;
}
```

Gọi hàm:

```csharp
int result = Add(3, 5); // result = 8
```

---

#### 1.3. Tham số (parameters) & đối số (arguments)

- **Tham số**: tên biến trong định nghĩa hàm.

  ```csharp
  static int Add(int a, int b) // a, b là tham số
  ```
- **Đối số**: giá trị truyền khi gọi hàm.

  ```csharp
  int x = Add(3, 5); // 3, 5 là đối số
  ```

---

#### 1.4. `ref` & `out`

Mặc định:

- Tham số truyền vào kiểu giá trị (int, double, bool, …) là **by value**:
  - Hàm nhận **bản sao** của biến.

`ref` & `out` cho phép:

- Hàm **thay đổi trực tiếp** giá trị biến bên ngoài.

**`ref`** – biến phải được **gán giá trị trước** khi truyền vào:

```csharp
static void Increase(ref int x)
{
    x = x + 1;
}

int a = 5;
Increase(ref a);  // a trở thành 6
```

**`out`** – biến **không cần gán trước**, nhưng **bắt buộc gán trong hàm**:

```csharp
static void GetUserInfo(out string name, out int age)
{
    name = "Nguyen Van A";
    age = 25;
}

string userName;
int userAge;
GetUserInfo(out userName, out userAge);
```

Sử dụng `TryParse` trong C# là ví dụ điển hình của `out`:

```csharp
string input = "123";
if (int.TryParse(input, out int number))
{
    Console.WriteLine("Số: " + number);
}
```

**Tư duy:**

- `ref` & `out` nên dùng **có chủ đích**, tránh lạm dụng gây khó đọc code.

---

#### 1.5. Overload (nạp chồng hàm)

**Overload**: nhiều hàm cùng tên nhưng khác:

- Số lượng tham số.
- Hoặc kiểu/thứ tự tham số.

Ví dụ:

```csharp
static int Add(int a, int b)
{
    return a + b;
}

static double Add(double a, double b)
{
    return a + b;
}

static int Add(int a, int b, int c)
{
    return a + b + c;
}
```

Gọi:

```csharp
int s1 = Add(1, 2);          // gọi hàm Add(int, int)
double s2 = Add(1.5, 2.5);   // gọi hàm Add(double, double)
int s3 = Add(1, 2, 3);       // gọi hàm Add(int, int, int)
```

---

### 2. Scope & vòng đời biến

#### 2.1. Scope (phạm vi)

- Biến khai báo trong **hàm**:
  - Chỉ dùng trong hàm đó.
- Biến trong **block** `{ }`:
  - Chỉ tồn tại trong `{ }`.

Ví dụ:

```csharp
static void DemoScope()
{
    int x = 10; // x sống trong toàn bộ hàm DemoScope

    if (x > 5)
    {
        int y = 20; // y chỉ sống trong block if
        Console.WriteLine(y);
    }

    // Console.WriteLine(y); // LỖI: y không tồn tại ở đây
}
```

#### 2.2. Vòng đời biến

- Biến local:
  - Được tạo khi vào block/hàm.
  - Bị huỷ khi ra khỏi block/hàm.
- Biến static/field:
  - Sống lâu hơn (theo vòng đời class/app).

👉 Hiểu scope & vòng đời giúp bạn:

- Tránh lỗi “dùng biến chưa khai báo”.
- Tránh xung đột tên, dễ quản lý dữ liệu.

---

### 3. Debug cơ bản trong Visual Studio

Mục tiêu:

- Biết cách:
  - Đặt **breakpoint**.
  - Dùng **Step Over (F10)**, **Step Into (F11)**.
  - Xem giá trị biến ở **Locals / Watch**.

#### 3.1. Breakpoint

- Breakpoint = điểm dừng chương trình để bạn **quan sát**.
- Cách đặt:
  - Click vào vùng lề trái trước dòng code.
  - Hoặc nhấn `F9` khi con trỏ đang ở dòng code.

Khi chạy bằng **F5**:

- Chương trình dừng tại breakpoint.
- Bạn có thể xem:
  - Biến local.
  - Call stack.

---

#### 3.2. Step Into, Step Over

- **F10 (Step Over)**:

  - Chạy qua hàm, không nhảy vào bên trong.
  - Dùng khi bạn tin rằng hàm con đã đúng, chỉ muốn xem luồng chính.
- **F11 (Step Into)**:

  - Nhảy vào trong hàm được gọi.
  - Dùng khi muốn debug chi tiết bên trong hàm đó.

Ví dụ:

```csharp
static void Main()
{
    int result = Add(3, 5);  // Đặt breakpoint ở đây
    Console.WriteLine(result);
}

static int Add(int a, int b)
{
    return a + b;
}
```

Khi dừng ở dòng `Add(3, 5);`:

- F10: chạy Add rồi dừng ở dòng tiếp theo.
- F11: nhảy vào trong thân hàm `Add`.

---

#### 3.3. Watch & Locals

- **Locals**:

  - Hiển thị tất cả biến local trong phạm vi hiện tại.
- **Watch**:

  - Bạn có thể thêm biến biểu thức để theo dõi riêng.
  - Ví dụ: `a + b`, `students.Count`.

Lợi ích:

- Thấy biến thay đổi theo từng bước → hiểu rõ cách chương trình chạy.

---

### 4. Tách chương trình lớn thành nhiều hàm – Ví dụ

Giả sử chương trình kiểm tra số nguyên tố (từ PHẦN 1) viết kiểu “dồn hết vào Main”:

```csharp
static void Main()
{
    Console.Write("Nhập n: ");
    string input = Console.ReadLine() ?? "";
    int n = int.Parse(input);

    bool isPrime = true;
    if (n < 2)
    {
        isPrime = false;
    }
    else
    {
        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
            {
                isPrime = false;
                break;
            }
        }
    }

    if (isPrime)
        Console.WriteLine($"{n} là số nguyên tố");
    else
        Console.WriteLine($"{n} không phải số nguyên tố");
}
```

Ta **tách hàm**:

```csharp
static bool IsPrime(int n)
{
    if (n < 2)
        return false;

    for (int i = 2; i <= Math.Sqrt(n); i++)
    {
        if (n % i == 0)
            return false;
    }

    return true;
}

static void Main()
{
    Console.Write("Nhập n: ");
    string input = Console.ReadLine() ?? "";

    if (!int.TryParse(input, out int n))
    {
        Console.WriteLine("Giá trị không hợp lệ.");
        return;
    }

    if (IsPrime(n))
        Console.WriteLine($"{n} là số nguyên tố");
    else
        Console.WriteLine($"{n} không phải số nguyên tố");
}
```

**Tư duy:**

- `IsPrime` là **khối logic có thể tái sử dụng**.
- `Main` chỉ còn:
  - Nhập/xuất.
  - Gọi `IsPrime`.

---

### 5. BÀI TẬP PHẦN 2

#### Bài 1 – Viết hàm xử lý mảng (cơ bản)

Viết các hàm sau:

1. `int Sum(int[] arr)` – trả về tổng các phần tử.
2. `int Max(int[] arr)` – trả về phần tử lớn nhất.
3. `int Min(int[] arr)` – trả về phần tử nhỏ nhất.

Trong `Main`:

- Nhập `n` (số phần tử).
- Nhập từng phần tử vào mảng.
- Gọi các hàm trên và in kết quả.

---

#### Bài 2 – Tách chương trình lớn thành nhiều hàm

Viết chương trình **quản lý điểm số**:

- Chia thành các hàm:

```csharp
static int[] NhapMangDiem()
static void InMang(int[] arr)
static double TinhTrungBinh(int[] arr)
static int DemSoDau(int[] arr, int diemDau = 5)
```

Trong `Main`:

1. Gọi `NhapMangDiem` để lấy mảng điểm.
2. Gọi `InMang` để in ra.
3. Gọi `TinhTrungBinh` để in điểm TB.
4. Gọi `DemSoDau` để in số lượng môn đậu.

---

#### Bài 3 – Sử dụng `ref` & `out` (nâng cao nhẹ)

Viết hàm:

```csharp
static void TinhTongVaTrungBinh(int[] arr, out int tong, out double trungBinh)
```

Trong `Main`:

1. Nhập mảng số nguyên.
2. Gọi `TinhTongVaTrungBinh`.
3. In `tong`, `trungBinh`.

---

### 6. Tổng kết PHẦN 2

Bạn đã:

- Hiểu rõ:
  - Hàm `void` / hàm có `return`.
  - Tham số, `ref`, `out`, overload.
  - Scope & vòng đời biến.
- Biết cách:
  - Dùng debugger (breakpoint, step into/over, watch).
  - Tách chương trình lớn thành các hàm nhỏ, dễ hiểu.

Đây là bước rất quan trọng để sau này:

- Viết OOP (class, object, method).
- Viết code automation (như Selenium) với **hàm rõ ràng**, tránh code rối trong `Main`.
