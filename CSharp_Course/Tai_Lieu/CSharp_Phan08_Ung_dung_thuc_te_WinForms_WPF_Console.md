## PHẦN 8 – ỨNG DỤNG THỰC TẾ (WINFORMS / WPF / CONSOLE NÂNG CAO)

Mục tiêu:

- Thấy được cách **ứng dụng kiến thức C# Core + OOP** vào:
  - WinForms.
  - WPF.
  - Console nâng cao (nếu bạn chưa đụng UI).
- Gợi ý **project thực tế**:
  - Quản lý sinh viên.
  - Quản lý kho.
  - Tool tự động (kết hợp Selenium – sẽ làm rõ hơn ở PHẦN 9).

> Lưu ý: phần này mang tính **định hướng**. Tuỳ bạn chọn 1 hướng để đào sâu: WinForms, WPF, hoặc Console nâng cao.

---

### 1. WinForms – ý tưởng & ví dụ đơn giản

WinForms:

- Công nghệ UI desktop **truyền thống** của .NET.
- Dễ học, phù hợp làm:
  - Tool nội bộ.
  - Form nhỏ quản lý dữ liệu.

#### 1.1. Tạo project WinForms

Trong Visual Studio:

1. `Create a new project`.
2. Chọn **Windows Forms App (.NET)** – C#.
3. Đặt tên, chọn .NET (6/7/8).

Visual sẽ tạo:

- `Form1.cs` – cửa sổ chính.

Bạn có thể:

- Kéo thả:
  - `TextBox`, `Button`, `Label`, `DataGridView`, ...
- Double-click vào button để tạo **event handler `Click`**.

Ví dụ (code trong `Form1.cs`):

```csharp
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnHello_Click(object sender, EventArgs e)
    {
        string name = txtName.Text;
        MessageBox.Show("Xin chào, " + name);
    }
}
```

Ở đây:

- `btnHello` là Button.
- `txtName` là TextBox.

---

#### 1.2. Ứng dụng: Quản lý sinh viên đơn giản (WinForms)

Ý tưởng:

- Form có các control:
  - TextBox: ID, Name, Score.
  - Button: Add, Remove, Save.
  - DataGridView: hiển thị danh sách.

Mô hình:

- Class `Student` (từ PHẦN 3).
- `List<Student> _students`.
- Sự kiện Button:
  - `Add`: đọc TextBox → tạo Student → thêm vào List → bind lại DataGridView.
  - `Save`: serialize `_students` ra JSON (PHẦN 5).

Tư duy:

- Bạn đang **kết hợp**:
  - OOP (class Student).
  - Collection (List).
  - File/JSON.
  - UI (WinForms).

---

### 2. WPF – UI hiện đại hơn WinForms (giới thiệu ngắn)

WPF:

- UI desktop hiện đại:
  - Sử dụng **XAML** để định nghĩa giao diện.
  - Hỗ trợ data binding mạnh.
- Phù hợp nếu:
  - Bạn muốn app UI đẹp hơn, flexible hơn WinForms.

Ví dụ XAML (đơn giản):

```xml
<Window x:Class="WpfDemo.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Demo" Height="200" Width="300">
    <StackPanel Margin="10">
        <TextBox Name="txtName" Margin="0,0,0,10" />
        <Button Content="Chào" Click="Button_Click" />
    </StackPanel>
</Window>
```

Code-behind:

```csharp
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        string name = txtName.Text;
        MessageBox.Show("Xin chào, " + name);
    }
}
```

Nếu bạn thích UI desktop nhiều, có thể chọn **đi sâu WPF + MVVM**.

---

### 3. Console nâng cao – nếu bạn muốn tập trung logic

Nếu chưa muốn đụng UI:

- Bạn có thể xây **ứng dụng console nâng cao**:
  - Có menu.
  - Lưu dữ liệu ra file/JSON.
  - Kết hợp async, OOP.

Ví dụ cấu trúc menu:

```csharp
while (true)
{
    Console.WriteLine("1. Quản lý sinh viên");
    Console.WriteLine("2. Quản lý kho");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            // Gọi hàm Quản lý sinh viên
            break;
        case "2":
            // Gọi hàm Quản lý kho
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Lựa chọn không hợp lệ");
            break;
    }
}
```

---

### 4. PROJECT GỢI Ý

Bạn nên chọn ÍT NHẤT 1 project để làm **thực tế**, có lưu dữ liệu:

#### 4.1. Quản lý sinh viên

Chức năng:

- Thêm / sửa / xoá sinh viên.
- Tìm kiếm theo tên / ID.
- Tính điểm trung bình.
- Lưu danh sách ra file JSON, tải lại khi mở app.

Áp dụng:

- Class `Student`.
- List, LINQ.
- File + JSON.
- Nếu là WinForms/WPF:
  - UI nhập thông tin + bảng hiển thị.

---

#### 4.2. Quản lý kho (sản phẩm)

Chức năng:

- Thêm sản phẩm: mã, tên, số lượng, giá.
- Nhập / xuất kho.
- Tính tổng giá trị tồn kho.

OOP:

- `class Product`.
- Có thể thêm:
  - `Category`.
  - `Supplier`.

---

#### 4.3. Tool tự động (kết hợp Selenium)

Ý tưởng đơn giản:

- Console app + Selenium:
  - Đọc danh sách account từ file JSON.
  - Mỗi account:
    - Login vào 1 trang.
    - Thực hiện 1 số thao tác.
    - Ghi log (OK/Fail).

Bạn đã có:

- C# cơ bản.
- OOP.
- File + JSON.
- (Và ở giáo trình Selenium: WebDriver, WebDriverWait, DOM, v.v.)

Đây là project cực tốt để:

- Chuẩn bị cho **PHẦN 9 – KẾT HỢP SELENIUM**.

---

### 5. Tổng kết PHẦN 8

Bạn:

- Đã thấy được hướng đi:
  - **WinForms**: dễ, nhanh, phù hợp tool nhỏ.
  - **WPF**: mạnh, đẹp, phù hợp app desktop nghiêm túc.
  - **Console nâng cao**: tốt để tập trung xử lý logic & chuẩn bị cho backend.
- Có project gợi ý:
  - Quản lý sinh viên.
  - Quản lý kho.
  - Tool tự động (Selenium).

Gợi ý:

- Hãy chọn 1 project **vừa sức nhưng có dữ liệu thật**, làm từ đầu đến cuối.
  - Đặt mục tiêu: code **có OOP**, **có lưu file**, **có menu rõ ràng**.

