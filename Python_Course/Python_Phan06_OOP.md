## PHẦN 6 – OOP TRONG PYTHON

Mục tiêu:

- Hiểu và áp dụng được:
  - `class` & `object`.
  - `__init__` (constructor).
  - Thuộc tính (attribute) & phương thức (method).
  - Encapsulation cơ bản.
  - Inheritance (kế thừa).
  - Polymorphism (đa hình).
  - Magic methods: `__str__`, `__len__`, … (giới thiệu cơ bản).

---

### 1. Class & Object trong Python

#### 1.1. Class là gì?

- **Class** = “bản thiết kế” cho đối tượng.
- Chứa:
  - Dữ liệu (thuộc tính).
  - Hành vi (phương thức).

Ví dụ đơn giản:

```python
class Person:
    """Lớp biểu diễn một người."""

    def __init__(self, name, age):
        self.name = name  # thuộc tính name
        self.age = age    # thuộc tính age

    def say_hello(self):
        print(f"Xin chào, tôi là {self.name}, {self.age} tuổi.")
```

#### 1.2. Object là gì?

- **Object** = 1 “thực thể cụ thể” được tạo ra từ class.

```python
p1 = Person("An", 20)
p2 = Person("Bình", 25)

p1.say_hello()
p2.say_hello()
```

Giải thích:

- `Person` là class.
- `p1`, `p2` là object.

---

### 2. `__init__` – “constructor” trong Python

- `__init__` là **phương thức đặc biệt**:
  - Được gọi **ngay sau khi object được tạo**.
  - Dùng để **khởi tạo thuộc tính**.

```python
class Point:
    def __init__(self, x, y):
        self.x = x
        self.y = y


p = Point(10, 20)
print(p.x, p.y)  # 10 20
```

Chú ý:

- `self`:
  - Tham số đầu tiên của mọi method trong class (trừ staticmethod).
  - Đại diện cho **chính object** đang gọi method đó.
  - Tương đương `this` trong C#/Java, nhưng Python dùng `self`.

---

### 3. Attribute & Method

#### 3.1. Thuộc tính (attribute)

- Thuộc tính gắn vào `self`:

```python
class Student:
    def __init__(self, student_id, name, score):
        self.student_id = student_id
        self.name = name
        self.score = score
```

Sử dụng:

```python
s = Student("SV001", "An", 8.5)
print(s.name)
s.score = 9.0       # sửa thuộc tính
```

---

#### 3.2. Phương thức (method)

```python
class Student:
    def __init__(self, student_id, name, score):
        self.student_id = student_id
        self.name = name
        self.score = score

    def is_pass(self):
        return self.score >= 5.0

    def print_info(self):
        status = "Đậu" if self.is_pass() else "Rớt"
        print(f"{self.student_id} - {self.name} - {self.score} - {status}")
```

Sử dụng:

```python
s = Student("SV001", "An", 8.5)
s.print_info()
```

---

### 4. Encapsulation (đóng gói) cơ bản

Python **không có** `private`, `public` cứng như C#/Java, nhưng có quy ước:

- Thuộc tính public:
  - Tên bình thường: `name`, `age`.
- Thuộc tính “private” (quy ước):
  - Bắt đầu bằng `_`: `_balance`.
  - Bắt đầu bằng `__`: `__secret` (name mangling).

Ví dụ:

```python
class BankAccount:
    def __init__(self, account_number, balance=0):
        self.account_number = account_number
        self._balance = balance  # quy ước: không nên truy cập trực tiếp từ ngoài

    def deposit(self, amount):
        if amount <= 0:
            print("Số tiền nạp phải > 0")
            return
        self._balance += amount

    def withdraw(self, amount):
        if amount <= 0 or amount > self._balance:
            print("Rút tiền không hợp lệ")
            return False
        self._balance -= amount
        return True

    def get_balance(self):
        return self._balance
```

Sử dụng:

```python
acc = BankAccount("123", 1000)
acc.deposit(500)
print(acc.get_balance())   # 1500
```

Tư duy:

- Dù Python cho phép truy cập `_balance` từ ngoài, nhưng **quy ước**:
  - Thuộc tính bắt đầu bằng `_` coi như “nội bộ”, không xài trực tiếp ở bên ngoài.

---

### 5. Inheritance – Kế thừa

#### 5.1. Class con kế thừa class cha

```python
class Animal:
    def __init__(self, name):
        self.name = name

    def speak(self):
        print(f"{self.name} phát ra âm thanh chung")


class Dog(Animal):
    def speak(self):
        print(f"{self.name} sủa: Gâu gâu")


class Cat(Animal):
    def speak(self):
        print(f"{self.name} kêu: Meo meo")
```

Sử dụng:

```python
dog = Dog("Milu")
cat = Cat("Tom")

dog.speak()
cat.speak()
```

Ở đây:

- `Dog(Animal)` = Dog kế thừa từ Animal.
- `Dog` override method `speak`.

---

#### 5.2. Gọi constructor cha với `super()`

```python
class Animal:
    def __init__(self, name):
        self.name = name


class Dog(Animal):
    def __init__(self, name, breed):
        super().__init__(name)  # gọi __init__ của Animal
        self.breed = breed
```

---

### 6. Polymorphism – Đa hình

Polymorphism = xử lý **nhiều loại object khác nhau** qua **cùng một interface**.

Ví dụ:

```python
animals = [
    Dog("Milu"),
    Cat("Tom"),
    Dog("Ku"),
]

for a in animals:
    a.speak()  # mỗi loại speak khác nhau
```

Python là **dynamic typing**, nên đa hình rất tự nhiên:

- Không cần interface / abstract class như C#/Java (dù Python cũng có `abc` module cho abstract).

---

### 7. Magic methods – `__str__`, `__len__`, …

Magic methods (dunder methods – double underscore):

- Cho phép bạn định nghĩa **hành vi đặc biệt** cho object.

#### 7.1. `__str__` – biểu diễn chuỗi

```python
class Student:
    def __init__(self, student_id, name, score):
        self.student_id = student_id
        self.name = name
        self.score = score

    def __str__(self):
        return f"{self.student_id} - {self.name} ({self.score})"


s = Student("SV001", "An", 8.5)
print(s)  # tự động gọi s.__str__()
```

---

#### 7.2. `__len__`

Cho phép dùng `len(obj)`:

```python
class MyList:
    def __init__(self, items=None):
        self.items = items or []

    def __len__(self):
        return len(self.items)


ml = MyList([1, 2, 3])
print(len(ml))  # 3
```

Ngoài ra còn nhiều magic methods khác:

- `__repr__`, `__eq__`, `__add__`, …
- Sẽ tiện khi bạn làm việc nhiều với OOP nâng cao (backend, data structures).

---

### 8. Ví dụ: Hệ thống tài khoản ngân hàng đơn giản (OOP)

```python
class Account:
    def __init__(self, account_number, balance=0):
        self.account_number = account_number
        self._balance = balance

    def deposit(self, amount):
        if amount <= 0:
            print("Số tiền nạp phải > 0")
            return
        self._balance += amount

    def withdraw(self, amount):
        if amount <= 0 or amount > self._balance:
            print("Rút tiền không hợp lệ")
            return False
        self._balance -= amount
        return True

    def get_balance(self):
        return self._balance

    def __str__(self):
        return f"Account {self.account_number}, Balance = {self._balance}"


class SavingAccount(Account):
    def __init__(self, account_number, balance=0, interest_rate=0.05):
        super().__init__(account_number, balance)
        self.interest_rate = interest_rate

    def add_interest(self):
        interest = self._balance * self.interest_rate
        self._balance += interest


def main():
    acc = SavingAccount("123", 1000, 0.1)
    print(acc)
    acc.deposit(500)
    print(acc)
    acc.add_interest()
    print(acc)


if __name__ == "__main__":
    main()
```

---

### 9. BÀI TẬP PHẦN 6

#### Bài 1 – Class `Student`

**Yêu cầu:**

- Tạo class `Student` với:
  - Thuộc tính: `student_id`, `name`, `score`.
  - Method:
    - `is_pass()` → trả về True/False.
    - `__str__()` → trả về chuỗi mô tả.
- Trong `main`:
  - Tạo list `Student`.
  - In thông tin từng sinh viên.

---

#### Bài 2 – Kế thừa `Employee`

**Yêu cầu:**

- Class cha `Employee`:
  - `name`, `base_salary`.
  - Method `get_salary()` → trả về `base_salary`.
- Class con:
  - `Developer(Employee)`:
    - Thêm `bonus`.
    - Override `get_salary()` → `base_salary + bonus`.
  - `Manager(Employee)`:
    - Thêm `allowance`.
    - Override `get_salary()` → `base_salary + allowance`.
- Tạo list nhân viên gồm cả Developer và Manager, in lương từng người.

---

#### Bài 3 – Dùng magic method

**Yêu cầu:**

- Tạo class `Vector2D`:
  - Thuộc tính: `x`, `y`.
  - `__str__` để in dạng `(x, y)`.
  - `__add__` để cộng 2 vector (`v1 + v2`).
- Trong `main`:
  - Tạo 2 vector.
  - In tổng của chúng.

Gợi ý:

```python
def __add__(self, other):
    return Vector2D(self.x + other.x, self.y + other.y)
```

---

### 10. Tổng kết PHẦN 6

Bạn đã:

- Hiểu:
  - Class, object, `__init__`.
  - Thuộc tính, method.
  - Encapsulation cơ bản.
  - Kế thừa, đa hình.
  - Một số magic methods quan trọng.

OOP là nền tảng để:

- Tổ chức code lớn (backend, tool automation, ứng dụng GUI).
- Kết hợp với Selenium, FastAPI/Django, hoặc các framework khác trong tương lai. 

