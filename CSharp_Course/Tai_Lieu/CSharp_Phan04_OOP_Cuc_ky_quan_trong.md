## PHẦN 4 – OOP TRONG C# (CỰC KỲ QUAN TRỌNG)

Mục tiêu:

- Nắm được:
  - `Class` & `Object`.
  - Constructor / Destructor.
  - Encapsulation (đóng gói) – `private`, `public`, `protected`.
  - Inheritance (kế thừa).
  - Polymorphism – `virtual`, `override`.
  - `interface`.
  - `abstract class`.
- Bài tập:
  - Quản lý nhân viên.
  - Hệ thống tài khoản ngân hàng.
  - So sánh `interface` vs `abstract`.

---

### 1. Class & Object

#### 1.1. Class là gì?

- **Class** là “bản thiết kế” (template) cho một kiểu dữ liệu mới.
- Chứa:
  - Thuộc tính (property / field).
  - Hành vi (method).

Ví dụ class `Person`:

```csharp
class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }

    public void SayHello()
    {
        Console.WriteLine($"Xin chào, tôi là {Name}, {Age} tuổi.");
    }
}
```

#### 1.2. Object là gì?

- **Object** (đối tượng) là **thực thể được tạo ra từ class**.

```csharp
Person p = new Person();
p.Name = "Nguyen Van A";
p.Age = 25;
p.SayHello();
```

`p` là một object cụ thể của class `Person`.

---

### 2. Constructor / Destructor

#### 2.1. Constructor

- Hàm đặc biệt được gọi khi **khởi tạo object**.
- Tên hàm **trùng với tên class**, không có kiểu trả về.

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    // Constructor không tham số
    public Person()
    {
        Name = "No name";
        Age = 0;
    }

    // Constructor có tham số
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}
```

Sử dụng:

```csharp
var p1 = new Person();                 // dùng constructor mặc định
var p2 = new Person("Anh", 22);        // dùng constructor có tham số
```

#### 2.2. Destructor

- Ít dùng trong C# hiện đại vì có **GC**.
- Cú pháp: `~ClassName()`.
- Gọi khi object bị thu gom rác.

Thông thường:

- Ta dùng `IDisposable` + `using` thay cho destructor.
- Ở giai đoạn này bạn chỉ cần **biết khái niệm**, không cần dùng nhiều.

---

### 3. Encapsulation – đóng gói (`private`, `public`, `protected`)

- Mục tiêu:
  - Ẩn chi tiết bên trong class.
  - Chỉ expose những gì cần thiết.

Các access modifier:

- `public`: truy cập được từ mọi nơi.
- `private`: chỉ dùng được trong chính class đó.
- `protected`: dùng được trong class đó và class kế thừa.

Ví dụ:

```csharp
class BankAccount
{
    // Chỉ cho phép truy cập từ bên ngoài qua method
    private decimal _balance;

    public string AccountNumber { get; private set; }

    public BankAccount(string accountNumber, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        _balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Số tiền nạp phải > 0");
            return;
        }
        _balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > _balance)
        {
            Console.WriteLine("Rút không hợp lệ");
            return false;
        }

        _balance -= amount;
        return true;
    }

    public decimal GetBalance()
    {
        return _balance;
    }
}
```

Ở đây:

- `_balance` là **private**:
  - Không cho bên ngoài sửa trực tiếp.
  - Chỉ chỉnh qua `Deposit` và `Withdraw`.

**Tư duy:**

- Đóng gói giúp:
  - Bảo vệ dữ liệu.
  - Dễ kiểm soát logic.

---

### 4. Inheritance – kế thừa

- Cho phép class **con** kế thừa thuộc tính & hành vi từ class **cha**.

```csharp
class Animal
{
    public string Name { get; set; } = "";

    public void Eat()
    {
        Console.WriteLine($"{Name} đang ăn");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine($"{Name} sủa: Gâu gâu!");
    }
}
```

Sử dụng:

```csharp
var dog = new Dog();
dog.Name = "Milu";
dog.Eat();   // từ Animal
dog.Bark();  // của Dog
```

**Tư duy:**

- Dùng kế thừa khi có mối quan hệ **“IS-A”**:
  - `Dog` **IS-A** `Animal`.
  - `SavingAccount` **IS-A** `BankAccount`.

---

### 5. Polymorphism – Đa hình (`virtual`, `override`)

Mục tiêu:

- Cho phép class con **override** (ghi đè) hành vi của class cha.

Ví dụ:

```csharp
class Animal
{
    public string Name { get; set; } = "";

    public virtual void MakeSound()
    {
        Console.WriteLine("Động vật phát ra âm thanh");
    }
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Gâu gâu");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Meo meo");
    }
}
```

Sử dụng:

```csharp
Animal a1 = new Dog { Name = "Milu" };
Animal a2 = new Cat { Name = "Tom" };

a1.MakeSound(); // Gâu gâu
a2.MakeSound(); // Meo meo
```

**Tại sao cần đa hình?**

- Bạn có thể xử lý **chung kiểu Animal**, nhưng hành vi cụ thể tuỳ loại.
- Rất quan trọng khi thiết kế hệ thống OOP lớn.

---

### 6. Interface

#### 6.1. Interface là gì?

- Interface giống như **bản hợp đồng**:
  - Chỉ khai báo **method, property**, không có code thực thi (cho tới C# mới có default implementation – tạm thời bỏ qua).
  - Class implement interface bắt buộc phải **cài đặt (implement)** tất cả thành viên.

Ví dụ:

```csharp
interface IShape
{
    double GetArea();
}

class Rectangle : IShape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public double GetArea()
    {
        return Width * Height;
    }
}

class Circle : IShape
{
    public double Radius { get; set; }

    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}
```

Sử dụng:

```csharp
IShape s1 = new Rectangle { Width = 3, Height = 4 };
IShape s2 = new Circle { Radius = 2 };

Console.WriteLine(s1.GetArea());
Console.WriteLine(s2.GetArea());
```

**Tư duy:**

- Interface định nghĩa **“class này làm được gì”**, không quan tâm “làm như thế nào”.

---

### 7. Abstract class

#### 7.1. Abstract class là gì?

- Class **trừu tượng**:
  - Không thể tạo object trực tiếp.
  - Có thể chứa:
    - Method **đã có code**.
    - Method **abstract** (chưa có code, bắt buộc class con override).

Ví dụ:

```csharp
abstract class AnimalBase
{
    public string Name { get; set; } = "";

    public void Eat()
    {
        Console.WriteLine($"{Name} đang ăn");
    }

    public abstract void MakeSound();
}

class Dog2 : AnimalBase
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Gâu gâu (abstract)");
    }
}
```

Sử dụng:

```csharp
AnimalBase dog = new Dog2 { Name = "Milu" };
dog.Eat();
dog.MakeSound();
```

---

### 8. So sánh `interface` vs `abstract class` (tóm tắt)

- **interface**:

  - Chỉ khai báo **hành vi** (method, property).
  - Class có thể implement **nhiều interface**.
  - Dùng để định nghĩa **hợp đồng**.
- **abstract class**:

  - Có thể chứa field, property, method thường, method abstract.
  - Class chỉ kế thừa **1 abstract class**.
  - Dùng khi các class con có **chung 1 phần code**.

Tư duy:

- Nếu mối quan hệ là **IS-A** chặt & có chia sẻ code chung → **abstract class**.
- Nếu chỉ muốn đảm bảo **tập hành vi** mà không quan tâm code chung → **interface**.

---

### 9. BÀI TẬP PHẦN 4

#### Bài 1 – Quản lý nhân viên

Thiết kế:

```csharp
class Employee
{
    public string Id { get; set; }
    public string Name { get; set; }
    public double Salary { get; set; }

    public void PrintInfo()
    {
        // In thông tin nhân viên
    }
}
```

Yêu cầu:

1. Tạo `List<Employee>`.
2. Thêm, sửa, xoá nhân viên.
3. Tìm nhân viên có lương cao nhất.
4. In danh sách nhân viên.

---

#### Bài 2 – Hệ thống tài khoản ngân hàng

Thiết kế:

```csharp
abstract class Account
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; protected set; }

    public void Deposit(decimal amount) {...}
    public abstract bool Withdraw(decimal amount);
}

class SavingAccount : Account
{
    public override bool Withdraw(decimal amount)
    {
        // Triển khai rút tiền, có thể giới hạn số dư tối thiểu
    }
}

class CheckingAccount : Account
{
    public override bool Withdraw(decimal amount)
    {
        // Triển khai rút, có thể cho phép âm tới hạn mức
    }
}
```

Yêu cầu:

1. Tạo vài tài khoản Saving / Checking.
2. Thực hiện:
   - Nạp tiền.
   - Rút tiền.
3. In số dư.

---

#### Bài 3 – So sánh `interface` vs `abstract`

Thiết kế:

1. `interface ILogger`:

```csharp
interface ILogger
{
    void LogInfo(string message);
    void LogError(string message);
}
```

2. Class `FileLogger` & `ConsoleLogger` implement `ILogger`.
3. Abstract class `BaseLogger`:

   - Chứa logic dùng chung (format timestamp).
   - Class con `FileLogger2`, `ConsoleLogger2` kế thừa `BaseLogger`.

So sánh:

- Khi nào dùng `ILogger`.
- Khi nào dùng `BaseLogger`.

---

### 10. Tổng kết PHẦN 4

Bạn đã nắm:

- Khái niệm OOP cốt lõi:
  - Class, Object.
  - Encapsulation.
  - Inheritance.
  - Polymorphism.
  - Interface.
  - Abstract class.
- Thực hành:
  - Quản lý nhân viên.
  - Hệ thống tài khoản ngân hàng.

OOP là **nền tảng** để:

- Viết ứng dụng WinForms/WPF.
- Tổ chức code Selenium, ASP.NET.
- Thiết kế hệ thống backend rõ ràng, dễ mở rộng.
