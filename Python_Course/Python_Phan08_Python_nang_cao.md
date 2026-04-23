## PHẦN 8 – PYTHON NÂNG CAO: LAMBDA, MAP/FILTER/REDUCE, ITERATOR, GENERATOR, DECORATOR, DATACLASS

Mục tiêu:

- Làm quen với các khái niệm Python nâng cao nhưng **rất hay gặp**:
  - Hàm `lambda`.
  - `map`, `filter`, `reduce`.
  - Iterator & Generator.
  - Decorator (mức cơ bản).
  - `dataclass`.

> Lưu ý: phần này nhiều khái niệm “trừu tượng” hơn – cứ đọc chậm, hiểu ý chính và xem ví dụ, không cần cố gắng “thuộc” hết ngay.

---

### 1. Lambda – hàm ẩn danh

#### 1.1. Khái niệm

- `lambda` = hàm **không tên**, thường dùng cho các hàm rất ngắn, truyền vào hàm khác.

Hàm bình thường:

```python
def square(x):
    return x * x
```

Hàm lambda tương đương:

```python
square = lambda x: x * x

print(square(5))  # 25
```

Tư duy:

- `lambda x: x * x` là hàm nhận `x` và trả về `x * x`.
- Chỉ nên dùng lambda cho **logic đơn giản 1 dòng**.

---

### 2. map / filter / reduce

Giả sử:

```python
numbers = [1, 2, 3, 4, 5]
```

#### 2.1. map – biến đổi từng phần tử

Không dùng map:

```python
squares = []
for n in numbers:
    squares.append(n * n)
```

Với `map` + lambda:

```python
squares = list(map(lambda x: x * x, numbers))
print(squares)  # [1, 4, 9, 16, 25]
```

---

#### 2.2. filter – lọc phần tử

```python
evens = list(filter(lambda x: x % 2 == 0, numbers))
print(evens)  # [2, 4]
```

Trong thực tế:

- Nhiều người thích dùng **list comprehension** hơn (đọc dễ hơn):

```python
evens = [x for x in numbers if x % 2 == 0]
```

---

#### 2.3. reduce – gộp danh sách thành 1 giá trị

`reduce` nằm trong module `functools`:

```python
from functools import reduce

numbers = [1, 2, 3, 4]

total = reduce(lambda acc, x: acc + x, numbers, 0)
print(total)  # 10
```

Giải thích:

- Khởi tạo `acc = 0`.
- Lần lượt:
  - `acc = 0 + 1`
  - `acc = 1 + 2`
  - `acc = 3 + 3`
  - `acc = 6 + 4` → 10.

Trong nhiều trường hợp:

- Có thể dùng `sum(numbers)` thay vì `reduce` cho cộng đơn giản.

---

### 3. Iterator & Generator

#### 3.1. Iterator là gì? (khái niệm)

- **Iterator** là đối tượng có thể:
  - Trả về từng phần tử một (dùng trong `for`).
  - Có method `__iter__()` và `__next__()`.

Ví dụ đơn giản (không cần tự implement vội):

```python
numbers = [1, 2, 3]
it = iter(numbers)   # lấy iterator

print(next(it))  # 1
print(next(it))  # 2
print(next(it))  # 3
# next(it) -> StopIteration
```

Mọi thứ bạn có thể duyệt bằng `for` đều dùng iterator phía dưới.

---

#### 3.2. Generator – hàm sinh giá trị dần dần

Generator là **hàm** dùng từ khoá `yield`:

```python
def count_up_to(n):
    i = 1
    while i <= n:
        yield i
        i += 1
```

Sử dụng:

```python
for num in count_up_to(5):
    print(num)
# 1 2 3 4 5
```

Khác với hàm thường:

- Hàm thường:
  - Chạy xong 1 lần, `return` 1 giá trị (hoặc list).
- Generator:
  - Mỗi lần `yield` trả về 1 giá trị → tạm dừng.
  - Lần sau tiếp tục từ chỗ dừng.

Ưu điểm:

- Không phải tạo cả list lớn trong bộ nhớ.
- Phù hợp với:
  - Dữ liệu lớn.
  - Dòng đọc từ file/log.

Ví dụ: đọc file dòng-by-dòng với generator (gợi ý, không cần vội).

---

### 4. Decorator (cơ bản)

#### 4.1. Ý tưởng

- Decorator là **hàm nhận vào một hàm, và trả về một hàm mới**.
- Dùng để:
  - Thêm tính năng cho hàm (log, đo thời gian, kiểm tra quyền, …) mà **không sửa trực tiếp hàm gốc**.

#### 4.2. Ví dụ: decorator log

```python
def log_call(func):
    def wrapper(*args, **kwargs):
        print(f"Gọi hàm {func.__name__} với args={args}, kwargs={kwargs}")
        result = func(*args, **kwargs)
        print(f"Hàm {func.__name__} trả về {result}")
        return result
    return wrapper
```

Dùng decorator:

```python
@log_call
def add(a, b):
    return a + b


@log_call
def say_hello(name):
    return f"Xin chào {name}"


add(3, 5)
say_hello("An")
```

Giải thích:

- `@log_call` trước định nghĩa hàm:
  - Tương đương: `add = log_call(add)`.
  - Hàm `add` thực tế là `wrapper`.

Ứng dụng:

- Log, check quyền, cache, retry, …

---

### 5. Dataclass – class dữ liệu gọn hơn

Trước đây:

```python
class Student:
    def __init__(self, student_id, name, score):
        self.student_id = student_id
        self.name = name
        self.score = score

    def __repr__(self):
        return f"Student({self.student_id!r}, {self.name!r}, {self.score!r})"
```

Với `dataclasses` (Python 3.7+):

```python
from dataclasses import dataclass


@dataclass
class Student:
    student_id: str
    name: str
    score: float
```

Tự động:

- Tạo `__init__`, `__repr__`, `__eq__`, …

Sử dụng:

```python
s1 = Student("SV001", "An", 8.5)
s2 = Student("SV002", "Binh", 7.0)
print(s1)  # Student(student_id='SV001', name='An', score=8.5)
```

Dataclass đặc biệt hữu ích khi:

- Bạn có nhiều class chỉ dùng để chứa dữ liệu (model).
- Kết hợp với JSON, DB, … rất tiện.

---

### 6. Ví dụ: dùng dataclass + list + filter

```python
from dataclasses import dataclass
from typing import List


@dataclass
class Student:
    student_id: str
    name: str
    score: float


def get_top_students(students: List[Student], min_score: float) -> List[Student]:
    return [s for s in students if s.score >= min_score]


def main():
    students = [
        Student("SV001", "An", 8.5),
        Student("SV002", "Binh", 7.0),
        Student("SV003", "Cuong", 9.0),
    ]

    top = get_top_students(students, 8.0)
    print("Sinh viên điểm >= 8.0:")
    for s in top:
        print(s)


if __name__ == "__main__":
    main()
```

---

### 7. BÀI TẬP PHẦN 8

#### Bài 1 – Dùng map/filter + lambda

**Yêu cầu:**

- Với list `numbers = [1, 2, 3, 4, 5, 6]`:
  - Dùng `map + lambda` để tạo list bình phương.
  - Dùng `filter + lambda` để lấy các số lẻ.

So sánh với cách dùng list comprehension.

---

#### Bài 2 – Generator

**Yêu cầu:**

- Viết generator:

```python
def even_numbers(limit):
    """Sinh ra các số chẵn từ 0 đến limit (bao gồm nếu chẵn)."""
```

- In ra các số chẵn ≤ 20.

---

#### Bài 3 – Decorator đo thời gian

**Yêu cầu:**

- Viết decorator `timing`:

```python
import time

def timing(func):
    ...
```

- Decorator:
  - Đo thời gian chạy của `func`.
  - In ra `"Hàm X chạy trong Y giây"`.
- Áp dụng với hàm:

```python
@timing
def slow_function():
    time.sleep(2)
```

---

#### Bài 4 – Dataclass

**Yêu cầu:**

- Dùng `@dataclass` để tạo class `Product`:
  - `id: str`, `name: str`, `price: float`, `quantity: int`.
- Tạo list `Product`.
- Viết hàm:
  - Tính tổng giá trị hàng tồn kho (`price * quantity`).

---

### 8. Tổng kết PHẦN 8

Bạn đã:

- Làm quen với:
  - Lambda, map/filter/reduce.
  - Iterator & Generator.
  - Decorator cơ bản.
  - Dataclass.

Những kiến thức này là “vũ khí” giúp code Python của bạn:

- Gọn hơn.
- Biểu đạt ý tưởng tốt hơn.
- Dễ áp dụng vào các thư viện, framework Python hiện đại.

Tiếp theo, **PHẦN 9 – PROJECT NHỎ**, chúng ta sẽ áp dụng tổng hợp: OOP + list + dict + file + exception để xây dựng **project console nhỏ hoàn chỉnh**, rồi refactor, tối ưu code. 

