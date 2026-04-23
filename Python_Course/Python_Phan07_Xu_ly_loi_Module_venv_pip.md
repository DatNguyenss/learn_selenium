## PHẦN 7 – XỬ LÝ LỖI & MODULE, VENV, PIP

Mục tiêu:

- Hiểu và dùng được:
  - `try / except / finally` để xử lý ngoại lệ.
  - Custom Exception.
  - `import` module, cấu trúc dự án nhiều file.
  - Virtual environment (`venv`) – môi trường ảo.
  - `pip` & quản lý package.

---

### 1. try / except / finally

#### 1.1. Lỗi (Exception) trong Python

Ví dụ:

```python
x = int("abc")  # ValueError
y = 1 / 0       # ZeroDivisionError
```

Nếu không xử lý, chương trình sẽ **dừng lại** và in stack trace.

---

#### 1.2. Cấu trúc `try / except`

```python
try:
    x = int(input("Nhập số nguyên: "))
    print("Bạn nhập:", x)
except ValueError as e:
    print("Lỗi: Vui lòng nhập số nguyên.")
    print("Chi tiết:", e)
```

Nhiều `except`:

```python
try:
    x = int(input("Nhập số nguyên: "))
    y = 10 / x
except ValueError:
    print("Vui lòng nhập số nguyên.")
except ZeroDivisionError:
    print("Không được chia cho 0.")
except Exception as e:
    print("Lỗi khác:", e)
```

---

#### 1.3. `finally`

```python
try:
    f = open("data.txt", "r", encoding="utf-8")
    content = f.read()
    print(content)
except FileNotFoundError:
    print("Không tìm thấy file.")
finally:
    print("Đóng file nếu đã mở.")
    try:
        f.close()
    except:
        pass
```

Thực tế:

- Ta thường dùng `with open` để **khỏi phải lo finally** cho file.

---

### 2. Custom Exception

Bạn có thể tạo lớp ngoại lệ riêng:

```python
class NegativeValueError(Exception):
    """Lỗi giá trị âm."""
    pass
```

Dùng trong function:

```python
def sqrt_positive(x):
    if x < 0:
        raise NegativeValueError("Không tính căn bậc hai của số âm")
    return x ** 0.5
```

Bắt lỗi:

```python
try:
    print(sqrt_positive(-4))
except NegativeValueError as e:
    print("Lỗi custom:", e)
```

Tư duy:

- Custom exception giúp **phân biệt loại lỗi** rõ ràng.
- Có ích khi viết thư viện, module lớn.

---

### 3. import module & tổ chức code nhiều file

#### 3.1. import module chuẩn

Ví dụ module chuẩn `math`:

```python
import math

print(math.sqrt(16))  # 4.0
print(math.pi)
```

Hoặc:

```python
from math import sqrt, pi

print(sqrt(25))
print(pi)
```

`as` – alias:

```python
import math as m
print(m.sqrt(9))
```

---

#### 3.2. Import file Python tự viết

Cấu trúc:

```text
project/
  main.py
  utils.py
```

`utils.py`:

```python
def add(a, b):
    return a + b
```

`main.py`:

```python
import utils

print(utils.add(3, 5))
```

Hoặc:

```python
from utils import add

print(add(3, 5))
```

Điều kiện:

- Folder `project` phải là **working directory** khi chạy.

---

### 4. Virtual environment (venv)

Vấn đề:

- Mỗi project có thể cần **bộ thư viện và version khác nhau**.
- Nếu cài tất cả bằng `pip` global:
  - Dễ xung đột version.

Giải pháp:

- **Virtual environment** – môi trường Python riêng cho từng project.

#### 4.1. Tạo venv (trên Windows)

Trong thư mục project, mở terminal:

```bash
python -m venv venv
```

Kích hoạt:

```bash
venv\Scripts\activate
```

Bạn sẽ thấy prompt đổi, ví dụ:

```text
(venv) C:\path\to\project>
```

Tắt venv:

```bash
deactivate
```

---

### 5. pip & quản lý package

`pip` là trình quản lý package của Python.

Kiểm tra version:

```bash
pip --version
```

Nếu bạn đang trong venv:

- Các lệnh `pip` sẽ cài vào venv, **không ảnh hưởng hệ thống toàn cục**.

#### 5.1. Cài đặt package

Ví dụ cài `requests`:

```bash
pip install requests
```

Sử dụng trong code:

```python
import requests

response = requests.get("https://httpbin.org/get")
print(response.status_code)
print(response.json())
```

---

#### 5.2. Danh sách package & requirements.txt

Xem danh sách:

```bash
pip list
```

Xuất ra file `requirements.txt`:

```bash
pip freeze > requirements.txt
```

Nội dung ví dụ:

```text
requests==2.31.0
urllib3==2.0.7
```

Chia sẻ cho người khác:

- Họ có thể:

```bash
pip install -r requirements.txt
```

👉 Đây là cách chuẩn để **ghi lại dependencies** của project.

---

### 6. Ví dụ nhỏ: project dùng module riêng + requests (venv + pip)

Giả sử project:

```text
my_project/
  venv/
  main.py
  api_client.py
  requirements.txt
```

`api_client.py`:

```python
import requests


def get_ip():
    """Gọi API để lấy IP public (ví dụ)."""
    url = "https://api.ipify.org?format=json"
    resp = requests.get(url, timeout=5)
    resp.raise_for_status()
    data = resp.json()
    return data.get("ip")
```

`main.py`:

```python
from api_client import get_ip


def main():
    try:
        ip = get_ip()
        print("IP của bạn là:", ip)
    except Exception as e:
        print("Có lỗi khi gọi API:", e)


if __name__ == "__main__":
    main()
```

`requirements.txt` (tạo bằng `pip freeze > requirements.txt` sau khi cài `requests`):

```text
requests==2.31.0
```

Tư duy:

- Bạn đã:
  - Tổ chức code nhiều file (module).
  - Dùng package bên ngoài (`requests`) quản lý bằng pip + venv.
  - Xử lý lỗi khi gọi API bằng `try/except`.

---

### 7. BÀI TẬP PHẦN 7

#### Bài 1 – Xử lý lỗi nhập số

**Yêu cầu:**

- Viết hàm:

```python
def input_int(prompt: str) -> int:
    """Yêu cầu người dùng nhập số nguyên, nếu sai thì hỏi lại."""
```

- Dùng `while True` + `try/except` để lặp lại cho đến khi người dùng nhập đúng.

---

#### Bài 2 – Custom exception

**Yêu cầu:**

- Tạo class exception `InvalidScoreError`.
- Viết hàm:

```python
def validate_score(score: float):
    """Ném InvalidScoreError nếu score < 0 hoặc score > 10."""
```

- Trong `main`, nhập điểm, gọi `validate_score`, bắt lỗi và in thông báo gọn gàng.

---

#### Bài 3 – Tạo venv & dùng pip (thực hành ngoài code)

**Yêu cầu (thao tác trên máy):**

1. Tạo thư mục project mới.
2. Tạo venv: `python -m venv venv`.
3. Activate venv.
4. `pip install requests`.
5. Viết file `test_requests.py`:

```python
import requests

resp = requests.get("https://httpbin.org/get")
print(resp.status_code)
```

6. Chạy file để kiểm tra.
7. Tạo `requirements.txt` từ venv.

---

### 8. Tổng kết PHẦN 7

Bạn đã:

- Biết:
  - Xử lý ngoại lệ với `try / except / finally`.
  - Tạo custom exception.
  - Import module chuẩn và module tự viết.
  - Tạo & dùng virtual environment (venv).
  - Cài package với pip, ghi lại vào `requirements.txt`.

Đây là những kỹ năng **cơ bản nhưng rất thực tế** khi bạn bắt đầu làm project Python nghiêm túc, đặc biệt trước khi bước vào **PYTHON NÂNG CAO** (lambda, iterator, decorator, dataclass) ở PHẦN 8. 

