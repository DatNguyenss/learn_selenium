## PHẦN 4 – CẤU TRÚC DỮ LIỆU TRONG PYTHON

Mục tiêu:

- Hiểu và dùng được:
  - `list`
  - `tuple`
  - `set`
  - `dict` (dictionary)
  - `list comprehension`
- Biết **khi nào nên dùng cấu trúc nào**.

---

### 1. List – danh sách có thứ tự, thay đổi được

#### 1.1. Khái niệm

- `list` là **danh sách có thứ tự**, **thay đổi được** (mutable).
- Tương đương:
  - `List<T>` trong C#.
  - `ArrayList` trong Java (nhưng Python list linh hoạt hơn).

Khai báo:

```python
numbers = [1, 2, 3, 4]
names = ["An", "Bình", "Cường"]
mixed = [1, "hello", True]  # Python cho phép trộn kiểu, nhưng không nên lạm dụng
```

Truy cập phần tử (index từ 0):

```python
print(numbers[0])   # 1
print(numbers[-1])  # 4 (index âm: từ cuối)
```

Sửa phần tử:

```python
numbers[1] = 20
print(numbers)  # [1, 20, 3, 4]
```

Thao tác phổ biến:

```python
numbers.append(5)        # thêm cuối
numbers.insert(1, 100)   # chèn 100 vào vị trí index 1
numbers.remove(3)        # xoá phần tử có giá trị 3 (nếu có)
x = numbers.pop()        # bỏ phần tử cuối, trả về giá trị
```

Duyệt list:

```python
for n in numbers:
    print(n)
```

---

### 2. Tuple – giống list nhưng không thay đổi được

#### 2.1. Khái niệm

- `tuple`:
  - Có thứ tự.
  - **Immutable** – không thay đổi được sau khi tạo.

Khai báo:

```python
point = (10, 20)
colors = ("red", "green", "blue")
```

Truy cập:

```python
print(point[0])  # 10
```

Không thể gán lại:

```python
# point[0] = 100  # LỖI: 'tuple' object does not support item assignment
```

Khi nào dùng tuple?

- Khi bạn muốn **giữ dữ liệu cố định**, không bị sửa nhầm.
- Ví dụ:
  - Tọa độ `(x, y)`.
  - Cặp `(width, height)`.

So sánh:

- `list` = thay đổi được.
- `tuple` = không thay đổi được.

---

### 3. Set – tập hợp không trùng, không có thứ tự

#### 3.1. Khái niệm

- `set`:
  - Không có thứ tự cố định.
  - Không chứa phần tử trùng nhau.

Khai báo:

```python
numbers = {1, 2, 3, 3, 2}
print(numbers)  # {1, 2, 3}
```

Ứng dụng:

- Loại bỏ phần tử trùng.
- Toán tập hợp:
  - Hợp (`union`).
  - Giao (`intersection`).
  - Hiệu (`difference`).

Ví dụ:

```python
a = {1, 2, 3}
b = {3, 4, 5}

print(a | b)   # {1, 2, 3, 4, 5} (union)
print(a & b)   # {3}             (intersection)
print(a - b)   # {1, 2}
```

---

### 4. Dictionary – ánh xạ key → value

#### 4.1. Khái niệm

- `dict` là **bảng ánh xạ**:
  - Mỗi key ánh xạ tới một value.
  - Key **không trùng**.

Khai báo:

```python
student = {
    "id": "SV001",
    "name": "Nguyen Van A",
    "score": 8.5,
}

print(student["name"])  # Nguyen Van A
```

Thêm / sửa:

```python
student["age"] = 20           # thêm
student["score"] = 9.0        # sửa
```

Duyệt:

```python
for key in student:
    print(key, "=", student[key])

for key, value in student.items():
    print(key, "=", value)
```

Khi nào dùng dict?

- Khi bạn cần **truy cập theo key** (id, username, mã, …).
- Ví dụ:
  - Lưu thông tin sinh viên theo mã.
  - Lưu cấu hình (`config["host"]`, `config["port"]`).

---

### 5. Khi nào dùng cấu trúc nào?

- **list**:
  - Danh sách cần **giữ thứ tự**, thường xuyên thêm/xoá/sửa.
  - Ví dụ: danh sách điểm, danh sách sinh viên, danh sách task.

- **tuple**:
  - Nhóm giá trị cố định, không muốn thay đổi.
  - Ví dụ: `(x, y)`, `(width, height)`.

- **set**:
  - Cần loại bỏ phần tử trùng.
  - Toán tập hợp (giao, hợp, hiệu).
  - Ví dụ: tập các tag, tập quyền của user.

- **dict**:
  - Cần ánh xạ `key → value`.
  - Truy cập nhanh theo key.
  - Ví dụ: sinh viên theo mã, cấu hình, mapping id→object.

---

### 6. List comprehension

List comprehension = cú pháp ngắn gọn để **tạo list** từ một sequence khác.

Cách “bình thường”:

```python
numbers = [1, 2, 3, 4, 5]
squares = []

for n in numbers:
    squares.append(n * n)

print(squares)  # [1, 4, 9, 16, 25]
```

List comprehension:

```python
numbers = [1, 2, 3, 4, 5]
squares = [n * n for n in numbers]
print(squares)
```

Thêm điều kiện:

```python
even_squares = [n * n for n in numbers if n % 2 == 0]
print(even_squares)  # [4, 16]
```

Cú pháp tổng quát:

```python
[biểu_thức for biến in iterable if điều_kiện]
```

**Lưu ý quan trọng:**

- List comprehension rất tiện, nhưng:
  - Không nên viết quá dài, quá phức tạp → khó đọc.
  - Nếu logic nhiều bước → nên dùng vòng `for` bình thường.

---

### 7. Ví dụ nhỏ: quản lý danh sách sinh viên (list + dict)

```python
def input_students():
    students = []
    n = int(input("Nhập số lượng sinh viên: "))

    for _ in range(n):
        sid = input("Mã SV: ")
        name = input("Tên: ")
        score = float(input("Điểm: "))

        student = {
            "id": sid,
            "name": name,
            "score": score,
        }
        students.append(student)

    return students


def print_students(students):
    for s in students:
        print(f"{s['id']} - {s['name']} - {s['score']}")


def get_top_students(students, min_score=8.0):
    """Trả về list sinh viên có điểm >= min_score (dùng list comprehension)."""
    return [s for s in students if s["score"] >= min_score]


def main():
    students = input_students()

    print("Danh sách sinh viên:")
    print_students(students)

    top_students = get_top_students(students, min_score=8.0)
    print("Sinh viên điểm >= 8.0:")
    print_students(top_students)


if __name__ == "__main__":
    main()
```

---

### 8. BÀI TẬP PHẦN 4

#### Bài 1 – Thao tác với list

**Yêu cầu:**

- Nhập 1 list số nguyên từ bàn phím (ví dụ: `1 5 3 2 5 1`).
- Tính:
  - Tổng.
  - Giá trị lớn nhất, nhỏ nhất.
  - List các số chẵn.

Gợi ý:

- Dùng `split()` để tách chuỗi.
- Dùng `int()` để ép từng phần tử.

---

#### Bài 2 – Dùng set để loại bỏ trùng

**Yêu cầu:**

- Nhập list số (có thể trùng).
- Tạo:
  - List không trùng (giữ thứ tự xuất hiện đầu).
  - Set các số xuất hiện.

Gợi ý:

- Có thể dùng `set()` để loại bỏ trùng, nhưng nếu muốn giữ thứ tự:

```python
seen = set()
unique = []
for x in numbers:
    if x not in seen:
        seen.add(x)
        unique.append(x)
```

---

#### Bài 3 – Từ chuỗi sang dict đếm tần suất

**Yêu cầu:**

- Nhập 1 chuỗi.
- Tạo `dict` đếm số lần xuất hiện của từng ký tự.

Ví dụ:

```text
Input: "hello"
Output: {'h': 1, 'e': 1, 'l': 2, 'o': 1}
```

Gợi ý:

```python
freq = {}
for ch in s:
    if ch in freq:
        freq[ch] += 1
    else:
        freq[ch] = 1
```

---

#### Bài 4 – List comprehension

Viết lại các yêu cầu sau bằng **list comprehension**:

1. Tạo list bình phương của các số từ 1 đến 10.
2. Tạo list các số chẵn từ 1 đến 20.
3. Từ list chuỗi tên, tạo list các tên viết hoa (`"an" → "AN"`).

---

### 9. Tổng kết PHẦN 4

Bạn đã:

- Nắm các cấu trúc dữ liệu chính của Python:
  - `list`, `tuple`, `set`, `dict`.
  - Biết khi nào nên dùng cái nào.
- Làm quen với:
  - `list comprehension`.
  - Kết hợp list + dict để quản lý dữ liệu (sinh viên).

Tiếp theo là **PHẦN 5 – STRING & FILE**, nơi ta học cách xử lý chuỗi chi tiết hơn, dùng `f-string`, và đọc/ghi file – nền tảng cho mọi ứng dụng thực tế. 

