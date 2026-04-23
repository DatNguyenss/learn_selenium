## PHẦN 1 – NỀN TẢNG PYTHON

Mục tiêu phần này:

- Hiểu **Python là gì**, dùng để làm gì.
- Cài đặt Python, chạy được **chương trình đầu tiên**.
- Nắm được **cách Python chạy code (interpreter)** – khác với C/C#/Java biên dịch.
- Biết:
  - Biến, kiểu dữ liệu cơ bản: `int`, `float`, `bool`, `str`.
  - **Dynamic typing** là gì (rất quan trọng trong Python).
  - Nhập/xuất với `input()` / `print()`.
  - Ép kiểu và các lỗi thường gặp của người mới.

Phong cách: **giải thích bản chất trước, cú pháp sau**, ví dụ đơn giản → nâng dần.

---

### 1. Python là gì? Dùng để làm gì?

- **Python** là một ngôn ngữ lập trình:
  - **Thông dịch** (interpreted) – code chạy trực tiếp mà không cần compile ra file `.exe` như C/C#.
  - **Đa mục đích** (general-purpose): dùng được cho rất nhiều thứ.
  - Cú pháp đơn giản, dễ đọc → phù hợp cho người mới.

Python thường được dùng để:

- **Automation / Scripting**: viết script tự động hoá thao tác lặp lại.
- **Web backend**: Django, Flask, FastAPI, ...
- **Data / AI / Machine Learning**: NumPy, Pandas, scikit-learn, TensorFlow, PyTorch,...
- **Test automation**: Selenium Python, pytest, ...

So sánh ngắn:

- Với **C/C++**:
  - C/C++: biên dịch, chạy rất nhanh, quản lý bộ nhớ chi tiết hơn.
  - Python: chậm hơn, nhưng viết nhanh, code gọn, đọc dễ.
- Với **C# / Java**:
  - C#/Java: kiểu tĩnh (static typing), phải khai báo kiểu rõ ràng.
  - Python: kiểu động (dynamic typing) – sẽ nói kỹ ở mục 5.

👉 Nếu mục tiêu của bạn là **automation, data, AI, backend** → Python là lựa chọn **rất hợp lý**.

---

### 2. Cài Python & chạy chương trình đầu tiên

#### 2.1. Cài Python

1. Vào trang chính thức: `https://www.python.org`.
2. Vào mục **Downloads**, chọn phiên bản **Python 3.x mới nhất**.
3. Khi chạy bộ cài trên Windows:
   - **RẤT QUAN TRỌNG**: tick chọn `Add Python 3.x to PATH`.

Kiểm tra cài đặt:

- Mở **Command Prompt / PowerShell**:

```bash
python --version
```

Hoặc:

```bash
py --version
```

Nếu thấy phiên bản (`Python 3.x.x`) → OK.

#### 2.2. Cách chạy Python

Có 3 cách phổ biến:

- **Interpreter trực tiếp (REPL)**:

```bash
python
```

Rồi gõ:

```python
print("Hello Python")
```

- **Chạy file `.py`**:
  - Tạo file `hello.py` với nội dung:

    ```python
    print("Hello Python")
    ```

  - Chạy:

    ```bash
    python hello.py
    ```

- **Dùng IDE/editor**:
  - VS Code, PyCharm, v.v.
  - Bạn có thể bấm nút Run để chạy file đang mở.

---

### 3. Cách Python chạy code (interpreter)

Khác với C/C#/Java:

- C/C#/Java:
  - Code → Compiler → Binary/IL → Runtime chạy.
  - Phải **compile trước** rồi mới chạy.

- Python:
  - Dùng **interpreter**:
    - Đọc code `.py`.
    - Dịch và chạy **trực tiếp từng dòng** (thực ra bên trong cũng có bước biên dịch sang bytecode `.pyc`, nhưng bạn không phải quan tâm nhiều ở giai đoạn này).

Điều này dẫn tới:

- Chạy **linh hoạt** hơn, rất tiện cho **thử nghiệm nhanh**.
- Nhưng:
  - **Lỗi** sẽ chỉ được phát hiện **khi chạy đến dòng đó**.
  - Ví dụ: lỗi ở dòng 100 sẽ không phát hiện nếu chương trình dừng ở dòng 50.

👉 KHI HỌC PYTHON:

- Phải **chạy code thường xuyên**, không nên viết quá dài rồi mới chạy.

---

### 4. Biến & kiểu dữ liệu cơ bản trong Python

#### 4.1. Khai báo biến – không cần ghi kiểu

Trong C#:

```csharp
int age = 20;
string name = "An";
```

Trong Python:

```python
age = 20        # số nguyên
name = "An"     # chuỗi
```

- Không cần ghi `int`, `string`.
- Python sẽ **tự suy ra kiểu** từ giá trị được gán.

---

#### 4.2. Kiểu số nguyên – `int`

```python
a = 10
b = -5
print(type(a))  # <class 'int'>
```

Python `int`:

- Có thể lớn bao nhiêu tuỳ ý (chỉ giới hạn bởi RAM).

---

#### 4.3. Kiểu số thực – `float`

```python
pi = 3.14159
rate = 1.5
print(type(pi))  # <class 'float'>
```

Lưu ý:

- Là **số thực dấu phẩy động** (floating-point).
- Độ chính xác không tuyệt đối (do cách máy tính lưu số thực).

---

#### 4.4. Kiểu logic – `bool`

```python
is_active = True
is_admin = False
print(type(is_active))  # <class 'bool'>
```

So sánh:

```python
x = 10
y = 20
print(x < y)   # True
print(x == y)  # False
```

---

#### 4.5. Chuỗi – `str`

```python
name = "Nguyen Van A"
message = 'Xin chao Python'

print(type(name))  # <class 'str'>
```

- Dùng **nháy đơn** `'...'` hoặc **nháy kép** `"..."` đều được.
- Python hỗ trợ:
  - Unicode → dễ viết tiếng Việt.

```python
msg = "Xin chào, mình là Python"
print(msg)
```

---

### 5. Dynamic typing là gì? (rất quan trọng)

**Static typing** (C/C#/Java):

- Kiểu biến được cố định **tại thời điểm compile**.
- Ví dụ C#:

```csharp
int x = 10;
// x = "abc";  // lỗi compile
```

**Dynamic typing** (Python):

- Kiểu biến được quyết định **khi chạy**.
- Bạn có thể **gán lại kiểu khác** cho cùng 1 tên biến (không khuyến khích, nhưng Python cho phép).

```python
x = 10          # x hiện là int
print(type(x))  # <class 'int'>

x = "hello"     # giờ x là str
print(type(x))  # <class 'str'>
```

Ưu điểm:

- Viết nhanh, ít “ceremony”.

Nhược điểm:

- Dễ mắc lỗi kiểu nếu không cẩn thận:

```python
x = 10
y = "5"
print(x + y)  # LỖI: TypeError: unsupported operand type(s) for +: 'int' and 'str'
```

👉 Tư duy:

- Dù Python là **dynamic typing**, bạn **vẫn nên giữ biến “ổn định kiểu”**:
  - Ví dụ: `age` luôn là số, `name` luôn là chuỗi.
  - Không đổi lung tung kiểu của cùng một biến trừ khi có lý do rõ ràng.

---

### 6. Input / Output trong Python

#### 6.1. `print()` – xuất ra màn hình

```python
print("Xin chào Python")

name = "An"
age = 20
print("Tên:", name, "- Tuổi:", age)
```

`print` tự động:

- Chuyển các tham số thành chuỗi.
- Thêm khoảng trắng giữa các tham số.
- Xuống dòng sau mỗi lần gọi (có thể thay đổi nếu cần).

---

#### 6.2. `input()` – đọc từ bàn phím

```python
name = input("Nhập tên của bạn: ")
print("Xin chào,", name)
```

Quan trọng:

- `input()` **luôn trả về kiểu `str`** (chuỗi), **kể cả bạn nhập số**.

Ví dụ:

```python
age = input("Nhập tuổi: ")
print(age, type(age))  # '25' <class 'str'>
```

Nếu bạn muốn **số nguyên**, phải ép kiểu (mục 7).

---

### 7. Ép kiểu & lỗi thường gặp

#### 7.1. Ép chuỗi sang số: `int()`, `float()`

```python
age_str = input("Nhập tuổi: ")

age = int(age_str)         # ép sang int
print(age, type(age))      # 25 <class 'int'>
```

Tương tự cho `float`:

```python
price_str = input("Nhập giá: ")
price = float(price_str)
print(price, type(price))
```

---

#### 7.2. Lỗi thường gặp: `ValueError`

Nếu chuỗi **không phải số hợp lệ**, `int()` / `float()` sẽ lỗi:

```python
age_str = "abc"
age = int(age_str)  # ValueError: invalid literal for int() with base 10: 'abc'
```

Nguyên nhân:

- Người dùng nhập chữ → không ép được sang số.

Giải pháp cơ bản (sau này sẽ kết hợp try/except):

```python
age_str = input("Nhập tuổi: ")

if age_str.isdigit():
    age = int(age_str)
    print("Tuổi:", age)
else:
    print("Vui lòng nhập số nguyên!")
```

> `str.isdigit()` kiểm tra chuỗi toàn là chữ số (đơn giản, chưa xử lý số âm, số thập phân).

---

#### 7.3. Ép kiểu khác: `str()`, `bool()`

```python
x = 123
print(str(x))  # "123"

print(bool(0))      # False
print(bool(1))      # True
print(bool(""))     # False
print(bool("abc"))  # True
```

Quy tắc `bool` trong Python:

- `0`, `0.0`, `""`, `[]`, `{}`, `set()`, `None` → `False`.
- Còn lại → `True`.

---

### 8. Ví dụ tổng hợp nhỏ: nhập thông tin người dùng

```python
# Ví dụ: nhập thông tin và in lại

name = input("Nhập họ tên: ")
age_str = input("Nhập tuổi: ")

if age_str.isdigit():
    age = int(age_str)
else:
    print("Tuổi không hợp lệ, đặt về 0")
    age = 0

height_str = input("Nhập chiều cao (m): ")

try:
    height = float(height_str)
except ValueError:
    print("Chiều cao không hợp lệ, đặt về 0.0")
    height = 0.0

print("------ THÔNG TIN ------")
print("Họ tên:", name)
print("Tuổi:", age)
print("Chiều cao:", height, "m")
```

Giải thích nhanh:

- Dùng `input()` để nhận dữ liệu.
- Dùng `isdigit()` và `try/except` để ép kiểu an toàn.
- Dùng `print()` để in kết quả.

---

### 9. BÀI TẬP PHẦN 1

#### Bài 1 – Xin chào người dùng

**Yêu cầu:**

- Hỏi tên và tuổi người dùng.
- In ra: `"Xin chào <tên>, bạn <tuổi> tuổi."`

Gợi ý:

- Dùng `input()`, `int()` và `print()`.

---

#### Bài 2 – Máy tính cộng đơn giản

**Yêu cầu:**

- Nhập 2 số từ bàn phím (cho phép số thực).
- In ra tổng của 2 số.

Gợi ý:

- Dùng `float()` để ép kiểu.
- Xử lý lỗi nếu người dùng nhập sai (có thể dùng `try/except` đơn giản, hoặc yêu cầu nhập lại – để sau).

---

#### Bài 3 – Kiểm tra năm sinh hợp lệ

**Yêu cầu:**

- Nhập năm sinh từ bàn phím.
- Nếu người dùng nhập không phải số → báo lỗi.
- Nếu là số, tính tuổi (lấy năm hiện tại tạm cho là 2026 hoặc dùng `datetime` sau này).

Gợi ý:

- Dùng `isdigit()` + `int()`.
- Không cần dùng `datetime` vội, có thể fix cứng năm hiện tại để dễ hiểu.

---

### 10. TỔNG KẾT PHẦN 1

Bạn cần nắm:

- Python là **ngôn ngữ thông dịch, dynamic typing**, dùng nhiều cho automation, data, AI.
- Biết cài Python, chạy file `.py`.
- Hiểu:
  - Biến, kiểu dữ liệu cơ bản: `int`, `float`, `bool`, `str`.
  - **Dynamic typing** và rủi ro nếu đổi kiểu lung tung.
  - `print()` để xuất, `input()` để nhập.
  - Ép kiểu với `int()`, `float()`, `str()`, `bool()`, và các lỗi `ValueError` thường gặp.

Khi bạn thấy thoải mái với các ví dụ & bài tập này, chúng ta chuyển sang **PHẦN 2 – TOÁN TỬ & ĐIỀU KHIỂN LUỒNG** để bắt đầu xử lý logic phức tạp hơn (if/else, vòng lặp). 

