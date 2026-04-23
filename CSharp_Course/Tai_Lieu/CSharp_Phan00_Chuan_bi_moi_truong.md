## PHẦN 0 – CHUẨN BỊ MÔI TRƯỜNG C# / .NET

Mục tiêu:

- Hiểu **.NET là gì**, **CLR là gì**.
- Biết **Project**, **Solution** khác nhau thế nào.
- Cài đặt **Visual Studio Community** + **.NET SDK**.
- Tạo và chạy được **project Console đầu tiên**.

---

### 1. .NET là gì?

- **.NET** là một **nền tảng/framework** của Microsoft để xây dựng:
  - Ứng dụng **desktop** (WinForms, WPF).
  - Ứng dụng **web** (ASP.NET, Web API).
  - **Console app**, **service**, **backend**, v.v.
- C# chỉ là **ngôn ngữ**; để code chạy được cần một **runtime** – đó là .NET.

Các khái niệm thường gặp:

- **.NET Framework**: đời cũ, chủ yếu cho Windows.
- **.NET (Core)**, nay gọi chung là **.NET 6/7/8…**:
  - Cross-platform: chạy trên Windows, Linux, macOS.
  - Đây là cái bạn nên dùng hiện tại.

👉 **Kết luận**: học C# hiện đại = học C# dựa trên **.NET (Core)** mới.

---

### 2. CLR là gì?

- **CLR (Common Language Runtime)** là **máy ảo** của .NET.
- Tương tự:
  - JVM của Java.
  - runtime của các ngôn ngữ khác.

Quy trình:

1. Bạn viết code C# (`.cs`).
2. Compiler C# biên dịch thành **IL (Intermediate Language)**.
3. CLR lúc chạy sẽ **dịch IL sang mã máy** phù hợp hệ điều hành (JIT – Just-In-Time).

CLR chịu trách nhiệm:

- **Quản lý bộ nhớ** (GC – Garbage Collector).
- **Xử lý exception**.
- **Bảo mật, đa luồng**, v.v.

👉 Bạn **không cần nhớ chi tiết kỹ thuật**, chỉ cần hiểu:

- CLR là môi trường giúp **code C# chạy được**, lo nhiều việc nặng cho mình.

---

### 3. Solution & Project trong Visual Studio

Khi mở Visual Studio, bạn sẽ thường thấy:

- **Solution (.sln)**: “túi lớn” chứa nhiều project.
  - Ví dụ solution `MyApp.sln`.
  - Bên trong có thể:
    - `MyApp.Console` (console app).
    - `MyApp.Web` (ASP.NET).
    - `MyApp.Core` (class library).

- **Project (.csproj)**: 1 đơn vị build riêng, sinh ra 1 output:
  - `.exe` (console, WinForms…).
  - `.dll` (class library).

Ví dụ:

- Bạn có thể có 1 solution duy nhất:
  - Trong đó 1 project Console + 1 project Library.

👉 Tư duy:

- **Solution** = level tổ chức lớn.
- **Project** = thực thể build được (app/thư viện).

---

### 4. Cài Visual Studio Community & .NET SDK

#### 4.1. Visual Studio Community

1. Truy cập trang chính thức của Microsoft (`https://visualstudio.microsoft.com`).
2. Tải bản **Visual Studio Community** (miễn phí).
3. Khi cài đặt:
   - Chọn workload:
     - **“.NET desktop development”** (bắt buộc).
     - Có thể thêm “ASP.NET and web development” nếu muốn.

#### 4.2. .NET SDK

- Nếu cài Visual Studio bản mới, **thường đã có sẵn .NET SDK**.
- Để kiểm tra:
  - Mở **Command Prompt / PowerShell**.
  - Gõ:

    ```bash
    dotnet --version
    ```

  - Nếu hiện số version (vd: `8.0.100`) → OK.
  - Nếu báo không tìm thấy lệnh:
    - Vào `https://dotnet.microsoft.com` tải **.NET SDK** mới nhất (không phải Runtime).

---

### 5. Tạo project Console đầu tiên với Visual Studio

Các bước (VS Community):

1. Mở Visual Studio.
2. Chọn **Create a new project**.
3. Chọn template **Console App** (C#, .NET).
4. Đặt tên project, ví dụ: `CSharpBasics`.
5. Chọn location, solution name (có thể trùng tên project).
6. Chọn .NET version (nên chọn .NET 6/7/8 trở lên).
7. Bấm **Create**.

Visual sẽ tạo:

- File `Program.cs` với code mẫu.

Ví dụ (mẫu .NET 6 trở lên):

```csharp
Console.WriteLine("Hello, World!");
```

Chạy chương trình:

- Bấm **F5** (Debug) hoặc `Ctrl + F5` (Run without Debugging).
- Cửa sổ Console hiện dòng: `Hello, World!`.

---

### 6. BÀI TẬP PHẦN 0

#### Bài 1 – Hello World

**Yêu cầu:**

- Tạo project console `CSharpIntro`.
- In ra màn hình: `Xin chào C#`.

Gợi ý code:

```csharp
Console.WriteLine("Xin chào C#");
```

---

#### Bài 2 – In thông tin cá nhân

**Yêu cầu:**

- In ra:
  - Họ tên.
  - Năm sinh.
  - Nghề nghiệp / mục tiêu học C#.

Ví dụ:

```csharp
Console.WriteLine("Họ tên: Nguyễn Văn A");
Console.WriteLine("Năm sinh: 1998");
Console.WriteLine("Mục tiêu: Học C# để làm automation testing");
```

**Mở rộng (tự làm):**

- Dùng `Console.ReadLine()` để:
  - Hỏi tên người dùng.
  - Sau đó in lại: “Xin chào, <tên>”.

Gợi ý:

```csharp
Console.Write("Nhập tên của bạn: ");
string name = Console.ReadLine() ?? "";
Console.WriteLine("Xin chào, " + name);
```

---

### 7. Tư duy tổng kết PHẦN 0

Trước khi bước vào C# Core, bạn cần:

- Cài đặt **đúng môi trường** (VS + .NET SDK).
- Hiểu sơ:
  - **.NET** là nền tảng, **C#** là ngôn ngữ.
  - **CLR** là runtime giúp code chạy.
  - **Solution** chứa nhiều **Project**.
- Tạo & chạy được **Console App đầu tiên**.

Khi đã OK phần này, bạn sẵn sàng chuyển sang **PHẦN 1 – C# CƠ BẢN**, nơi ta đi vào:

- Biến, kiểu dữ liệu.
- Toán tử.
- Cấu trúc điều khiển.
- Nhập/xuất Console và các bài tập tính toán cơ bản. 

