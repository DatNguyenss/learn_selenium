## PHẦN 5 – STRING & FILE TRONG PYTHON

Mục tiêu:

- Hiểu và dùng được:
  - Kiểu `str` & các thao tác chuỗi thường dùng.
  - `f-string` để format chuỗi gọn, dễ đọc.
  - Đọc / ghi file văn bản.
  - `with open` – quản lý tài nguyên đúng cách.
  - Xử lý encoding cơ bản (UTF-8, tiếng Việt).

---

### 1. String (`str`) & thao tác chuỗi

#### 1.1. Khai báo chuỗi

```python
s1 = "Hello"
s2 = 'Xin chào'
s3 = """Chuỗi
Nhiều dòng"""
```

- `"` hoặc `'` đều là string.
- `""" ... """` cho phép chuỗi nhiều dòng.

Python hỗ trợ Unicode:

```python
msg = "Xin chào, Python!"
print(msg)
```

---

#### 1.2. Truy cập ký tự & cắt chuỗi (slicing)

```python
s = "Python"

print(s[0])     # 'P'
print(s[-1])    # 'n'

print(s[0:2])   # 'Py'
print(s[1:4])   # 'yth'
print(s[:3])    # 'Pyt'
print(s[3:])    # 'hon'
print(s[:])     # 'Python'
```

Lưu ý:

- `s[a:b]` lấy từ index `a` tới `b-1`.

---

#### 1.3. Một số method quan trọng

```python
s = "  Xin Chào Python  "

print(len(s))               # độ dài chuỗi
print(s.lower())            # chữ thường
print(s.upper())            # chữ hoa
print(s.strip())            # bỏ khoảng trắng đầu & cuối
print(s.replace("Python", "C#"))  # thay thế
```

Tách chuỗi:

```python
line = "An,Binh,Cuong"
names = line.split(",")     # ["An", "Binh", "Cuong"]
```

Nối chuỗi:

```python
names = ["An", "Binh", "Cuong"]
result = ", ".join(names)   # "An, Binh, Cuong"
```

Kiểm tra tiền tố/hậu tố:

```python
filename = "data.txt"

print(filename.endswith(".txt"))  # True
print(filename.startswith("data"))  # True
```

---

#### 1.4. Chuỗi là immutable

- Giống `string` trong C#:
  - `str` là **bất biến** (immutable).
- Mọi “sửa đổi” thực chất tạo chuỗi mới.

```python
s = "abc"
s2 = s.replace("a", "x")
print(s)   # "abc"
print(s2)  # "xbc"
```

---

### 2. f-string – format chuỗi hiện đại

Trước đây (C style):

```python
name = "An"
age = 20
print("Tên: %s, Tuổi: %d" % (name, age))
```

Hoặc:

```python
print("Tên: {}, Tuổi: {}".format(name, age))
```

**f-string** (Python 3.6+):

```python
name = "An"
age = 20

print(f"Tên: {name}, Tuổi: {age}")
```

Bạn có thể chèn **biểu thức**:

```python
a = 3
b = 5
print(f"{a} + {b} = {a + b}")
```

Định dạng số:

```python
pi = 3.14159265
print(f"Pi = {pi:.2f}")  # Pi = 3.14 (2 chữ số thập phân)
```

👉 **Khuyên dùng f-string** cho mọi trường hợp format chuỗi mới.

---

### 3. Đọc / ghi file – khái niệm cơ bản

#### 3.1. `open()` – cách cũ (chưa có `with`)

```python
f = open("data.txt", "w", encoding="utf-8")
f.write("Xin chào file!\n")
f.close()
```

Nhược điểm:

- Nếu bạn quên `close()`, file có thể không được ghi đúng hoặc bị “khóa”.

👉 Vì vậy, ta dùng `with open` (mục 4).

---

#### 3.2. Các mode thường dùng

- `"r"`: đọc (read) – file phải tồn tại.
- `"w"`: ghi (write) – tạo mới, **xóa nội dung cũ nếu tồn tại**.
- `"a"`: append – ghi nối vào cuối file (giữ nội dung cũ).
- `"r+"`: đọc + ghi.

Encoding:

- Để ghi/đọc tiếng Việt, nên luôn chỉ rõ: `encoding="utf-8"`.

---

### 4. `with open` – cách chuẩn, an toàn

#### 4.1. Ghi file

```python
text = "Xin chào, đây là dòng đầu tiên.\nĐây là dòng thứ hai."

with open("output.txt", "w", encoding="utf-8") as f:
    f.write(text)
```

Giải thích:

- `with` đảm bảo:
  - Dù có lỗi bên trong block, file vẫn được **đóng** đúng cách.
- `as f`: `f` là “file handle” để thao tác.

---

#### 4.2. Đọc toàn bộ file

```python
with open("output.txt", "r", encoding="utf-8") as f:
    content = f.read()

print(content)
```

Đọc từng dòng:

```python
with open("output.txt", "r", encoding="utf-8") as f:
    for line in f:
        line = line.strip()  # bỏ \n
        print(line)
```

Hoặc:

```python
with open("output.txt", "r", encoding="utf-8") as f:
    lines = f.readlines()  # list các dòng

for line in lines:
    print(line.strip())
```

---

### 5. Xử lý encoding (tiếng Việt)

#### 5.1. Ghi & đọc UTF-8

```python
data = "Xin chào, đây là tiếng Việt có dấu: ă â ê ô ơ ư đ"

with open("viet.txt", "w", encoding="utf-8") as f:
    f.write(data)

with open("viet.txt", "r", encoding="utf-8") as f:
    text = f.read()

print(text)
```

Nếu bạn **không chỉ rõ encoding**, Python sẽ dùng **mặc định của hệ điều hành**:

- Dễ gây lỗi khi chia sẻ file giữa máy khác hệ điều hành.

👉 **Khuyên dùng**: luôn ghi rõ `encoding="utf-8"` cho file text.

---

#### 5.2. Lỗi thường gặp: `UnicodeDecodeError` / `UnicodeEncodeError`

- `UnicodeDecodeError`:
  - Xảy ra khi Python cố **đọc file** nhưng encoding không khớp.
  - Ví dụ: file thực chất là UTF-8, nhưng bạn đọc với `encoding="latin-1"`.

- `UnicodeEncodeError`:
  - Xảy ra khi **ghi** text có ký tự không hợp lệ đối với encoding.

Giải pháp:

- Đảm bảo **file và code cùng dùng UTF-8**.
- Nếu bạn phải đọc file encoding lạ (do hệ thống cũ), có thể cần dùng:
  - `encoding="latin-1"` hoặc `encoding="cp1258"` (Windows tiếng Việt cũ) – nhưng chỉ khi bạn hiểu rõ.

---

### 6. Ví dụ: Ghi & đọc danh sách sinh viên từ file (text đơn giản)

Định dạng file `students.txt`:

```text
SV001,Nguyen Van A,8.5
SV002,Tran Thi B,7.0
```

Code:

```python
def save_students(students, filename="students.txt"):
    with open(filename, "w", encoding="utf-8") as f:
        for s in students:
            line = f"{s['id']},{s['name']},{s['score']}\n"
            f.write(line)


def load_students(filename="students.txt"):
    students = []
    try:
        with open(filename, "r", encoding="utf-8") as f:
            for line in f:
                line = line.strip()
                if not line:
                    continue
                sid, name, score_str = line.split(",")
                student = {
                    "id": sid,
                    "name": name,
                    "score": float(score_str),
                }
                students.append(student)
    except FileNotFoundError:
        print("Chưa có file sinh viên, bắt đầu với danh sách rỗng.")
    return students


def main():
    students = load_students()
    print("Danh sách sinh viên đọc từ file:")
    for s in students:
        print(s)

    # Thêm 1 sinh viên mới
    new_student = {
        "id": "SV003",
        "name": "Le Van C",
        "score": 9.0,
    }
    students.append(new_student)

    save_students(students)
    print("Đã lưu lại danh sách sinh viên.")


if __name__ == "__main__":
    main()
```

---

### 7. BÀI TẬP PHẦN 5

#### Bài 1 – Xử lý chuỗi

**Yêu cầu:**

- Nhập 1 câu từ bàn phím.
- In:
  - Số ký tự.
  - Số từ (tách theo khoảng trắng).
  - Câu viết hoa toàn bộ.
  - Câu viết thường toàn bộ.

Gợi ý:

- Dùng `len()`, `split()`, `upper()`, `lower()`, `strip()`.

---

#### Bài 2 – Ghi nhật ký (log) ra file

**Yêu cầu:**

- Mỗi lần chạy chương trình:
  - Hỏi người dùng nhập 1 dòng “nhật ký”.
  - Ghi vào file `log.txt` dạng:

```text
2026-02-05 21:30:01 - Hôm nay tôi học Python
```

Gợi ý:

- Dùng `datetime.datetime.now()` (sẽ tìm hiểu kỹ hơn sau) để lấy thời gian.
- Mở file với mode `"a"` (append).

---

#### Bài 3 – Đọc file & thống kê

**Yêu cầu:**

- Đọc file văn bản (UTF-8).
- Đếm:
  - Số dòng.
  - Tổng số từ.
  - Tần suất xuất hiện của từng từ (có thể đơn giản, phân tách theo khoảng trắng, bỏ qua hoa/thường).

Gợi ý:

- Dùng `dict` để đếm tần suất.
- Có thể xử lý đơn giản:

```python
clean_word = word.strip(".,!?;:").lower()
```

---

### 8. Tổng kết PHẦN 5

Bạn đã:

- Nắm:
  - Kiểu `str` và các thao tác chuỗi thông dụng.
  - `f-string` để format chuỗi.
  - Cách dùng `with open` để đọc/ghi file an toàn.
  - Khái niệm encoding, đặc biệt UTF-8 cho tiếng Việt.
- Thực hành:
  - Lưu & đọc lại dữ liệu (danh sách sinh viên) từ file text.

Tiếp theo là **PHẦN 6 – OOP TRONG PYTHON**, nơi bạn sẽ học cách tạo `class`, `object`, dùng `__init__`, kế thừa, đa hình – rất quan trọng nếu sau này bạn làm automation, backend hoặc ứng dụng lớn. 

