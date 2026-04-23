## PHẦN 7 – C# NÂNG CAO: DELEGATE, FUNC/ACTION, EVENT, GENERICS, DI (CƠ BẢN)

Mục tiêu:

- Hiểu và dùng được:
  - Delegate.
  - `Func<>` / `Action<>`.
  - Event.
  - Generics (`List<T>`, `Dictionary<TKey, TValue>`, tự tạo class generic).
  - Khái niệm Dependency Injection (DI) ở mức cơ bản.

> Lưu ý: phần này là “nâng cao nhẹ” – không nhất thiết phải thuộc hết, nhưng nên hiểu bản chất để sau này đọc code người khác không bị “mù”.

---

### 1. Delegate

#### 1.1. Delegate là gì?

- Delegate là **kiểu dữ liệu đại diện cho một phương thức** (giống “con trỏ hàm”).
- Cho phép:
  - Truyền hàm như tham số.
  - Lưu hàm vào biến.

Ví dụ định nghĩa delegate:

```csharp
public delegate int MathOperation(int a, int b);
```

Hàm phù hợp với delegate trên:

```csharp
static int Add(int x, int y) => x + y;
static int Sub(int x, int y) => x - y;
```

Sử dụng:

```csharp
MathOperation op = Add;
int result1 = op(3, 4); // 7

op = Sub;
int result2 = op(10, 3); // 7
```

**Tư duy:**

- Delegate giúp **code linh hoạt**:
  - Hàm có thể nhận vào behavior khác nhau tuỳ tình huống.

---

### 2. Func / Action

Trong C#, thay vì tự khai báo delegate, ta hay dùng sẵn:

- `Func<in T1,..., out TResult>` – delegate có **giá trị trả về**.
- `Action<in T1,...>` – delegate **không trả về** (`void`).

Ví dụ:

```csharp
Func<int, int, int> add = (a, b) => a + b;
int x = add(3, 5); // 8
```

`Action`:

```csharp
Action<string> print = s => Console.WriteLine("Hello " + s);
print("C#");
```

Kết hợp với method:

```csharp
static int Multiply(int a, int b) => a * b;

Func<int, int, int> mul = Multiply;
Console.WriteLine(mul(2, 4));
```

---

### 3. Event

#### 3.1. Event là gì?

- **Event** thường dùng để:
  - Báo cho nơi khác biết **có sự kiện xảy ra** (click, hoàn thành tải xong, v.v.).
  - Mô hình publish/subscribe.

Event thường dựa trên delegate:

```csharp
public delegate void ThresholdReachedHandler(int currentValue);

class Counter
{
    private int _count;
    public event ThresholdReachedHandler? ThresholdReached;

    public void Increase()
    {
        _count++;
        Console.WriteLine("Count = " + _count);

        if (_count >= 5)
        {
            ThresholdReached?.Invoke(_count);
        }
    }
}
```

Sử dụng:

```csharp
static void Main()
{
    var counter = new Counter();

    // đăng ký event
    counter.ThresholdReached += OnThresholdReached;

    for (int i = 0; i < 7; i++)
    {
        counter.Increase();
    }
}

static void OnThresholdReached(int value)
{
    Console.WriteLine($"Ngưỡng đạt tới: {value}");
}
```

**Tư duy:**

- Event tách biệt:
  - Nơi **phát ra sự kiện**.
  - Nơi **lắng nghe & xử lý**.

---

### 4. Generics

#### 4.1. Tại sao cần Generics?

Hãy so sánh:

- Không generics:

```csharp
ArrayList list = new ArrayList();
list.Add(1);
list.Add("abc"); // OK nhưng dễ lỗi runtime
```

- Với generics:

```csharp
List<int> numbers = new List<int>();
numbers.Add(1);
// numbers.Add("abc"); // LỖI compile, an toàn hơn
```

Generics cho phép:

- Tạo class, method **dùng được cho nhiều kiểu** nhưng vẫn **an toàn kiểu**.

#### 4.2. Tự tạo class Generic

Ví dụ `Box<T>`:

```csharp
class Box<T>
{
    public T Value { get; set; }

    public Box(T value)
    {
        Value = value;
    }

    public void Print()
    {
        Console.WriteLine("Giá trị trong Box: " + Value);
    }
}
```

Sử dụng:

```csharp
var intBox = new Box<int>(10);
intBox.Print();

var stringBox = new Box<string>("Hello");
stringBox.Print();
```

#### 4.3. Generic method

```csharp
static void Swap<T>(ref T a, ref T b)
{
    T temp = a;
    a = b;
    b = temp;
}

int x = 1, y = 2;
Swap(ref x, ref y); // x=2, y=1

string s1 = "A", s2 = "B";
Swap(ref s1, ref s2); // s1="B", s2="A"
```

---

### 5. Dependency Injection (DI) – Khái niệm cơ bản

#### 5.1. Vấn đề nếu không dùng DI

Ví dụ:

```csharp
class FileLogger
{
    public void Log(string message) { /* ghi file */ }
}

class UserService
{
    private FileLogger _logger = new FileLogger();

    public void CreateUser(string name)
    {
        // tạo user
        _logger.Log("Tạo user " + name);
    }
}
```

Nhược điểm:

- `UserService` **phụ thuộc chặt** vào `FileLogger`:
  - Muốn đổi sang `ConsoleLogger` phải sửa code bên trong `UserService`.

#### 5.2. Dùng interface + Inject phụ thuộc từ ngoài

```csharp
interface ILogger
{
    void Log(string message);
}

class FileLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine("[File] " + message);
    }
}

class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine("[Console] " + message);
    }
}

class UserService
{
    private readonly ILogger _logger;

    // Inject qua constructor
    public UserService(ILogger logger)
    {
        _logger = logger;
    }

    public void CreateUser(string name)
    {
        // logic tạo user
        _logger.Log("Tạo user " + name);
    }
}
```

Sử dụng:

```csharp
ILogger logger = new ConsoleLogger(); // hoặc FileLogger
var userService = new UserService(logger);

userService.CreateUser("Nguyen Van A");
```

**Tư duy:**

- `UserService` **không còn phụ thuộc vào class cụ thể**:
  - Chỉ phụ thuộc vào interface `ILogger`.
- Cái cụ thể (`ConsoleLogger` hay `FileLogger`) **được truyền từ bên ngoài (inject)**.

Đây là ý tưởng cốt lõi của DI:

- **Không tự new phụ thuộc bên trong**, mà nhận từ ngoài vào (constructor / setter).
- Sau này, frameworks như ASP.NET Core dùng container DI để tự quản lý việc này.

---

### 6. BÀI TẬP GỢI Ý PHẦN 7

#### Bài 1 – Dùng Func/Action để tái sử dụng logic

Viết hàm:

```csharp
static int TinhToan(int a, int b, Func<int, int, int> phepToan)
```

Trong `Main`:

1. Gọi:
   - `TinhToan(3, 5, (x, y) => x + y);`
   - `TinhToan(3, 5, (x, y) => x * y);`
2. In kết quả.

Mục tiêu:

- Thấy cách **truyền hành vi** (hàm) vào 1 hàm chung.

---

#### Bài 2 – Event đơn giản

Tạo class `CountdownTimer`:

```csharp
class CountdownTimer
{
    public event Action<int>? Tick;       // mỗi giây
    public event Action? Completed;       // khi xong

    public async Task StartAsync(int seconds)
    {
        for (int i = seconds; i >= 1; i--)
        {
            Tick?.Invoke(i);
            await Task.Delay(1000);
        }
        Completed?.Invoke();
    }
}
```

Trong `Main`:

1. Đăng ký event:

```csharp
timer.Tick += s => Console.WriteLine("Còn: " + s);
timer.Completed += () => Console.WriteLine("Hết giờ!");
```

2. Gọi `await timer.StartAsync(5);`.

---

#### Bài 3 – DI cơ bản

1. Định nghĩa `ILogger` với 2 method: `LogInfo`, `LogError`.
2. Tạo 2 class `ConsoleLogger`, `FileLogger` implement `ILogger`.
3. Class `OrderService`:
   - Nhận `ILogger` trong constructor.
   - Có method `CreateOrder(string orderId)` ghi log.
4. Trong `Main`, lần lượt:
   - Tạo `OrderService` với `ConsoleLogger`.
   - Tạo `OrderService` với `FileLogger`.

Mục tiêu:

- Cảm nhận rõ lợi ích của DI:
  - Thay đổi logger mà không sửa `OrderService`.

---

### 7. Tổng kết PHẦN 7

Bạn đã:

- Làm quen với:
  - Delegate, `Func<>`, `Action<>`.
  - Event.
  - Generics (tự tạo class/method generic).
  - Khái niệm DI cơ bản qua ví dụ `ILogger`.

Đây là những “viên gạch nâng cao” để:

- Đọc & hiểu code C# thực tế (project lớn).
- Sau này dùng các framework:
  - **ASP.NET Core** (DI là cốt lõi).
  - **Selenium + Page Object + DI** để tổ chức automation chuyên nghiệp. 

