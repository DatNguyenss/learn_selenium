## PHẦN 3 – HÀM & TƯ DUY CODE TRONG PYTHON

Mục tiêu:

- Hiểu:
  - Hàm (function) là gì, tại sao phải dùng.
  - Tham số, giá trị trả về (`return`).
  - Tham số mặc định (default parameter).
  - `*args`, `**kwargs`.
  - Scope biến (local / global).
  - Docstring – viết tài liệu cho hàm.
- Bắt đầu **chia nhỏ bài toán** thành các hàm nhỏ, dễ đọc và dễ test.

---

### 1. Hàm là gì? Tại sao cần hàm?

- **Hàm** = một khối code:
  - Có **tên**.
  - Thực hiện một nhiệm vụ cụ thể.
  - Có thể **gọi lại nhiều lần**.

Lý do phải dùng hàm:

- Tránh lặp code.
- Dễ đọc (mỗi hàm làm 1 việc rõ ràng).
- Dễ test, dễ sửa.

Trong C/C#/Java cũng có hàm/phương thức; trong Python, khái niệm y như vậy.

---

### 2. Định nghĩa & gọi hàm trong Python

#### 2.1. Hàm không tham số, không trả về

```python
def say_hello():
    print("Xin chào từ hàm say_hello!")


say_hello()  # Gọi hàm
```

Giải thích:

- `def` – từ khoá để định nghĩa hàm.
- `say_hello` – tên hàm.
- `()` – danh sách tham số (ở đây không có).
- `:` – bắt đầu thân hàm.
- Dòng bên trong phải **indent 4 space**.

---

#### 2.2. Hàm có tham số và trả về giá trị

```python
def add(a, b):
    result = a + b
    return result


x = add(3, 5)
print(x)  # 8
```

Chú ý:

- `return` kết thúc hàm và trả về giá trị.
- Nếu hàm không có `return`, Python ngầm trả về `None`.

---

### 3. Tham số & `return`

Bạn có thể:

- Truyền bất kỳ kiểu nào vào tham số (do Python dynamic typing).

Ví dụ:

```python
def greet(name):
    print("Xin chào,", name)


greet("An")
greet("Bình")
```

Hàm có thể trả về nhiều giá trị (thực chất là 1 tuple):

```python
def get_name_and_age():
    name = "An"
    age = 20
    return name, age


ten, tuoi = get_name_and_age()
print(ten, tuoi)
```

---

### 4. Tham số mặc định (default parameter)

```python
def greet(name="bạn"):
    print("Xin chào,", name)


greet("An")   # Xin chào, An
greet()       # Xin chào, bạn
```

Lưu ý:

- Tham số có giá trị mặc định phải đặt **sau** các tham số không mặc định.

```python
def func(a, b=0):
    ...

# def func(a=0, b):  # SAI, Python sẽ báo lỗi
```

---

### 5. `*args` và `**kwargs`

#### 5.1. `*args` – nhận nhiều tham số vị trí

```python
def sum_all(*args):
    total = 0
    for num in args:
        total += num
    return total


print(sum_all(1, 2, 3))          # 6
print(sum_all(5, 10, 15, 20))    # 50
```

Giải thích:

- `*args` gom các tham số position vào thành **tuple**.

---

#### 5.2. `**kwargs` – nhận nhiều tham số key=value

```python
def print_info(**kwargs):
    for key, value in kwargs.items():
        print(key, "=", value)


print_info(name="An", age=20, city="Hanoi")
```

Giải thích:

- `**kwargs` gom tham số dạng `key=value` thành **dict**.

Kết hợp:

```python
def demo(a, b=0, *args, **kwargs):
    print("a =", a)
    print("b =", b)
    print("args =", args)
    print("kwargs =", kwargs)


demo(1, 2, 3, 4, x=10, y=20)
```

---

### 6. Scope biến (local / global)

#### 6.1. Biến local

```python
def my_func():
    x = 10  # biến local
    print("Trong hàm, x =", x)


my_func()
# print(x)  # LỖI: x không tồn tại ngoài hàm
```

Biến local:

- Chỉ tồn tại **bên trong hàm**.
- Ra khỏi hàm là biến bị huỷ.

---

#### 6.2. Biến global

```python
x = 5  # biến global


def change():
    global x      # báo cho Python là muốn dùng biến global x
    x = 10


print("Trước:", x)  # 5
change()
print("Sau:", x)    # 10
```

**Cảnh báo:**

- Lạm dụng `global` làm code khó hiểu, khó debug.
- Thực tế: nên **tránh dùng global**, thay vào đó:
  - Trả về giá trị từ hàm.
  - Dùng class / object để quản lý state.

---

### 7. Docstring – viết tài liệu cho hàm

Docstring = chuỗi mô tả đặt ngay **sau dòng `def`**:

```python
def add(a, b):
    """
    Cộng hai số a và b.

    Args:
        a (int | float): Số thứ nhất.
        b (int | float): Số thứ hai.

    Returns:
        int | float: Tổng của a và b.
    """
    return a + b
```

Lợi ích:

- Khi dùng IDE, bạn sẽ thấy gợi ý hàm + mô tả.
- Giúp người khác (và chính bạn trong tương lai) hiểu hàm làm gì.

Có thể xem docstring bằng:

```python
print(add.__doc__)
```

---

### 8. Ví dụ: tách chương trình thành nhiều hàm

Bài toán: **nhập danh sách điểm, tính trung bình, tìm max/min**.

Version “dồn hết vào main” (không nên):

```python
n = int(input("Nhập số lượng điểm: "))
scores = []

for _ in range(n):
    score = float(input("Nhập điểm: "))
    scores.append(score)

total = 0
for s in scores:
    total += s

avg = total / len(scores)
max_score = max(scores)
min_score = min(scores)

print("Điểm:", scores)
print("Trung bình:", avg)
print("Cao nhất:", max_score)
print("Thấp nhất:", min_score)
```

Tách thành hàm:

```python
def input_scores():
    """Nhập danh sách điểm từ bàn phím và trả về list[float]."""
    n = int(input("Nhập số lượng điểm: "))
    scores = []
    for _ in range(n):
        score = float(input("Nhập điểm: "))
        scores.append(score)
    return scores


def calc_average(scores):
    """Tính điểm trung bình."""
    if not scores:
        return 0.0
    return sum(scores) / len(scores)


def print_report(scores):
    """In báo cáo điểm."""
    avg = calc_average(scores)
    max_score = max(scores) if scores else 0
    min_score = min(scores) if scores else 0

    print("Điểm:", scores)
    print("Trung bình:", avg)
    print("Cao nhất:", max_score)
    print("Thấp nhất:", min_score)


def main():
    scores = input_scores()
    print_report(scores)


if __name__ == "__main__":
    main()
```

Giải thích thêm:

- `if __name__ == "__main__":`:
  - Đảm bảo `main()` chỉ chạy khi file được chạy trực tiếp, **không chạy khi file được import như module** (sẽ nói kỹ hơn ở phần module).

---

### 9. BÀI TẬP PHẦN 3

#### Bài 1 – Hàm kiểm tra số nguyên tố

**Yêu cầu:**

- Viết hàm:

```python
def is_prime(n: int) -> bool:
    ...
```

- Hàm trả về `True` nếu `n` là số nguyên tố, ngược lại `False`.
- Trong `main`, nhập `n`, gọi `is_prime(n)` và in kết quả.

Gợi ý:

- Số nguyên tố:
  - Lớn hơn 1.
  - Không chia hết cho số nào trong `[2, sqrt(n)]`.

---

#### Bài 2 – Hàm xử lý chuỗi

Viết các hàm:

```python
def count_vowels(s: str) -> int:
    """Đếm số nguyên âm a, e, i, o, u trong chuỗi."""

def is_palindrome(s: str) -> bool:
    """Kiểm tra chuỗi đối xứng (bỏ qua khoảng trắng, không phân biệt hoa thường)."""
```

Trong `main`:

1. Nhập chuỗi.
2. In:
   - Số nguyên âm.
   - Chuỗi có phải palindrome không.

---

#### Bài 3 – Dùng `*args`, `**kwargs`

**Yêu cầu:**

1. Viết hàm:

```python
def multiply_all(*args):
    """Trả về tích của tất cả tham số số học truyền vào."""
```

2. Viết hàm:

```python
def print_config(**kwargs):
    """In ra các cấu hình dạng key = value."""
```

Trong `main`:

- Gọi `multiply_all(2, 3, 4)` → 24.
- Gọi `print_config(host="localhost", port=3306, debug=True)`.

---

### 10. Tổng kết PHẦN 3

Bạn đã:

- Hiểu:
  - Hàm, tham số, `return`.
  - Default parameter, `*args`, `**kwargs`.
  - Scope local/global, hạn chế dùng `global`.
  - Docstring để mô tả hàm.
- Bắt đầu:
  - Tách chương trình thành nhiều hàm nhỏ.
  - Viết code gọn, dễ hiểu, dễ test hơn.

Đây là bước đệm để sang **PHẦN 4 – CẤU TRÚC DỮ LIỆU**, nơi ta sẽ học về `list`, `tuple`, `set`, `dict` và cách kết hợp chúng với hàm để giải quyết bài toán thực tế. 

