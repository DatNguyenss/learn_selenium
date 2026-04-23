## PHẦN 6 – LẬP TRÌNH BẤT ĐỒNG BỘ (ASYNC / AWAIT, TASK)

Mục tiêu:

- Hiểu:
  - Khái niệm **Task**.
  - `async` / `await`.
  - Sự khác nhau cơ bản giữa **Thread** và **Task**.
  - Deadlock cơ bản là gì (ở mức khái niệm).
- Bài tập:
  - Giả lập tải dữ liệu (fake API).
  - Delay bất đồng bộ.

---

### 1. Tại sao cần bất đồng bộ?

Ví dụ:

- Bạn viết app console / WinForms / WPF:
  - Gọi API, tải file, đọc database mất vài giây.
- Nếu làm **đồng bộ**:
  - UI bị **đơ**.
  - Người dùng không thao tác được.

**Bất đồng bộ** cho phép:

- Chương trình **không bị chặn** trong khi chờ I/O.
- Tận dụng tốt hơn tài nguyên.

---

### 2. Task là gì?

- `Task` đại diện cho **một công việc đang chạy hoặc sẽ chạy** (thường là bất đồng bộ).

Các dạng:

- `Task` (không trả về kết quả).
- `Task<T>` (trả về kết quả kiểu `T`).

Ví dụ:

```csharp
using System.Threading.Tasks;

Task myTask = Task.Run(() =>
{
    // Code chạy trên thread pool
    Console.WriteLine("Đang chạy trong Task");
});

myTask.Wait(); // Chờ task hoàn thành
```

Task trả về kết quả:

```csharp
Task<int> sumTask = Task.Run(() =>
{
    int s = 0;
    for (int i = 0; i < 100; i++)
    {
        s += i;
    }
    return s;
});

int result = sumTask.Result; // hoặc await sumTask trong async
Console.WriteLine("Tổng: " + result);
```

---

### 3. `async` và `await`

#### 3.1. Hàm async

- Một hàm đánh dấu `async`:
  - Bên trong có thể dùng `await`.
  - Thường trả về:
    - `Task`
    - `Task<T>`
    - (Special case: `async void` – nên hạn chế, chỉ dùng cho event handler trong UI)

Ví dụ:

```csharp
static async Task DemoAsync()
{
    Console.WriteLine("Bắt đầu");
    await Task.Delay(2000); // chờ 2 giây nhưng không block thread
    Console.WriteLine("Kết thúc sau 2 giây");
}
```

Gọi từ `Main` (C# 7.1 trở lên cho phép `async Main`):

```csharp
static async Task Main(string[] args)
{
    await DemoAsync();
}
```

Nếu dùng `Main` không async, có thể:

```csharp
static void Main(string[] args)
{
    DemoAsync().GetAwaiter().GetResult();
}
```

---

#### 3.2. `await` là gì?

- `await` dùng **trong hàm async**:
  - Chờ Task hoàn thành.
  - Trong thời gian chờ, **thread có thể làm việc khác** (đặc biệt trong UI app).

Ví dụ giả lập gọi API:

```csharp
static async Task<string> FakeCallApiAsync()
{
    Console.WriteLine("Gửi request...");
    await Task.Delay(3000); // giả lập chờ API 3 giây
    Console.WriteLine("Nhận response");
    return "Dữ liệu từ API";
}

static async Task Main(string[] args)
{
    Console.WriteLine("Bắt đầu");

    string data = await FakeCallApiAsync();
    Console.WriteLine("Kết quả: " + data);

    Console.WriteLine("Kết thúc");
}
```

---

### 4. Thread vs Task (ở mức khái niệm)

- **Thread**:

  - Là luồng thực thi **thấp hơn**.
  - Quản lý trực tiếp thread **phức tạp hơn**, dễ sai.
- **Task**:

  - Abstraction (trừu tượng) cao hơn:
    - Dựa trên ThreadPool.
    - Dễ kết hợp với async/await.

Tư duy đơn giản:

- Với C# hiện đại:
  - Ưu tiên dùng **Task + async/await** để xử lý bất đồng bộ.
  - Chỉ dùng Thread trực tiếp khi thật sự cần (hiếm).

---

### 5. Deadlock cơ bản (khái niệm)

Deadlock:

- Hai (hoặc nhiều) luồng/Task **chờ lẫn nhau mãi mãi** → kẹt.

Ví dụ điển hình trong async:

- Trong app UI (WinForms/WPF/ASP.NET cũ đủ kiểu):

```csharp
// Sai (có thể gây deadlock trong môi trường đồng bộ hoá context)
var result = SomeAsyncMethod().Result;
```

Thay vì:

```csharp
var result = await SomeAsyncMethod();
```

Trong console app đơn giản:

- Thường ít gặp deadlock phức tạp.
- Nhưng nên **quen với pattern async/await chuẩn**, tránh `.Result` / `.Wait()` trên Task nếu không cần.

---

### 6. BÀI TẬP PHẦN 6

#### Bài 1 – Giả lập tải dữ liệu

Viết hàm:

```csharp
static async Task<string> LoadDataAsync(string name, int delayMs)
```

Trong đó:

- In: `"Bắt đầu tải {name}"`.
- `await Task.Delay(delayMs)`.
- In: `"Kết thúc tải {name}"`.
- Trả về string: `"Dữ liệu của {name}"`.

Trong `Main`:

1. Gọi:

   ```csharp
   var data1 = await LoadDataAsync("File A", 2000);
   var data2 = await LoadDataAsync("File B", 3000);
   ```
2. In kết quả.

Mở rộng:

- Dùng `Task.WhenAll` để chạy song song:

```csharp
var t1 = LoadDataAsync("File A", 2000);
var t2 = LoadDataAsync("File B", 3000);

await Task.WhenAll(t1, t2);

Console.WriteLine(t1.Result);
Console.WriteLine(t2.Result);
```

---

#### Bài 2 – Delay bất đồng bộ (so sánh với `Thread.Sleep`)

Viết 2 hàm:

```csharp
static void SleepBlocking()
{
    Console.WriteLine("Blocking 3s...");
    Thread.Sleep(3000);
    Console.WriteLine("Done blocking.");
}

static async Task SleepNonBlockingAsync()
{
    Console.WriteLine("Non-blocking 3s...");
    await Task.Delay(3000);
    Console.WriteLine("Done non-blocking.");
}
```

Trong `Main`:

- Gọi từng hàm và quan sát:
  - Với console đơn giản sẽ không thấy khác biệt lớn.
  - Nhưng hiểu rằng:
    - `Thread.Sleep` **chặn** luồng hiện tại.
    - `Task.Delay` cho phép async/await hoạt động mượt hơn trong app UI/server.

---

### 7. Tổng kết PHẦN 6

Bạn đã:

- Hiểu:
  - Task & async/await ở mức cơ bản.
  - Sự khác nhau khái quát giữa Thread & Task.
  - Khái niệm deadlock khi dùng `.Result` / `.Wait()` không đúng chỗ.
- Thực hành:
  - Giả lập tải dữ liệu bất đồng bộ.
  - So sánh Sleep blocking vs Delay non-blocking.

Kiến thức này:

- Rất hữu ích khi bạn viết:
  - Ứng dụng **WinForms/WPF** (tránh đơ UI).
  - **Backend ASP.NET** (xử lý nhiều request).
  - Kết hợp với Selenium nếu cần chạy nhiều luồng/test song song.
