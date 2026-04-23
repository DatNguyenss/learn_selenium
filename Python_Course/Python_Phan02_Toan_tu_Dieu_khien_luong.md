## PHẦN 2 – TOÁN TỬ & ĐIỀU KHIỂN LUỒNG

Mục tiêu:

- Hiểu và dùng được:
  - Toán tử số học, so sánh, logic.
  - Cấu trúc điều kiện: `if / elif / else`.
  - Vòng lặp: `for`, `while`.
  - Từ khoá: `break`, `continue`, `pass`.
  - Hàm `range()`.
- Viết các chương trình đơn giản dùng điều kiện + vòng lặp.

---

### 1. Toán tử số học & logic trong Python

#### 1.1. Toán tử số học

Các toán tử cơ bản (giống C/C#/Java):

- `+` (cộng)
- `-` (trừ)
- `*` (nhân)
- `/` (chia thực – luôn trả về `float`)
- `//` (chia lấy phần nguyên)
- `%` (mod – phần dư)
- `**` (lũy thừa)

Ví dụ:

```python
a = 10
b = 3

print(a + b)   # 13
print(a - b)   # 7
print(a * b)   # 30
print(a / b)   # 3.3333333333333335
print(a // b)  # 3  (chia nguyên)
print(a % b)   # 1
print(a ** b)  # 1000 (10^3)
```

**Lưu ý so với C/C#/Java:**

- `a / b` trong Python 3 **luôn là số thực** (`float`), kể cả `a`, `b` là `int`.

---

#### 1.2. Toán tử so sánh

- `==` : bằng
- `!=` : khác
- `>`  : lớn hơn
- `<`  : nhỏ hơn
- `>=` : lớn hơn hoặc bằng
- `<=` : nhỏ hơn hoặc bằng

```python
x = 5
y = 10

print(x == y)  # False
print(x != y)  # True
print(x < y)   # True
print(x >= 5)  # True
```

---

#### 1.3. Toán tử logic

- `and`
- `or`
- `not`

```python
is_admin = True
is_active = False

print(is_admin and is_active)  # False
print(is_admin or is_active)   # True
print(not is_admin)            # False
```

Khác với C/C#/Java:

- C#/Java dùng `&&`, `||`, `!`.
- Python dùng từ khóa `and`, `or`, `not`.

---

### 2. Cấu trúc điều kiện `if / elif / else`

#### 2.1. Cú pháp cơ bản (rất chú ý INDENT)

```python
age = 18

if age >= 18:
    print("Đủ 18 tuổi")
else:
    print("Chưa đủ 18 tuổi")
```

Khác với C/C#/Java:

- Python **không dùng `{}`** để đánh dấu block.
- Python dùng **dấu hai chấm `:` + thụt đầu dòng (indent)**.

Quy tắc indent:

- Mặc định dùng **4 dấu cách** (PEP8).
- Không nên trộn **tab** và **space** tùy tiện.

---

#### 2.2. `if / elif / else` nhiều nhánh

```python
score = 85

if score >= 90:
    print("Giỏi")
elif score >= 75:
    print("Khá")
elif score >= 50:
    print("Trung bình")
else:
    print("Yếu")
```

**Lỗi thường gặp của người mới:**

- Quên dấu `:` sau `if`, `elif`, `else`.
- Indent sai (ví dụ chỉ indent 2 dấu cách ở 1 dòng, 4 ở dòng khác).

---

### 3. Vòng lặp `for` và `while`

#### 3.1. `for` trong Python (for-each)

Trong C/C#/Java thường:

```csharp
for (int i = 0; i < 10; i++) { ... }
```

Trong Python, `for` thường lặp **qua phần tử của collection**:

```python
for x in [1, 2, 3]:
    print(x)
```

Hoặc dùng `range()` (xem mục 5):

```python
for i in range(5):
    print(i)
```

---

#### 3.2. `while`

```python
count = 0

while count < 5:
    print("count =", count)
    count += 1
```

Lưu ý:

- `while` lặp đến khi điều kiện **còn True**.
- Cẩn thận **vòng lặp vô hạn** nếu quên tăng biến.

```python
while True:
    # Vòng lặp vô hạn – cần break ở đâu đó
    ...
```

---

### 4. `break`, `continue`, `pass`

#### 4.1. `break`

- Thoát hẳn khỏi vòng lặp gần nhất.

```python
for i in range(1, 11):
    if i == 5:
        break
    print(i)

# Kết quả: 1 2 3 4
```

---

#### 4.2. `continue`

- Bỏ qua phần còn lại của vòng lặp hiện tại, nhảy sang lần lặp tiếp theo.

```python
for i in range(1, 6):
    if i == 3:
        continue
    print(i)

# Kết quả: 1 2 4 5
```

---

#### 4.3. `pass`

- `pass` = “không làm gì cả”.
- Dùng khi cú pháp yêu cầu phải có 1 dòng code, nhưng bạn **chưa muốn làm gì**.

```python
for i in range(5):
    pass  # TODO: sẽ xử lý sau

def my_function():
    pass  # Chưa implement, để sau
```

---

### 5. `range()` – hàm rất quan trọng trong Python

`range()` tạo ra **một dãy số nguyên** (không phải list thực sự trong Python 3, mà là 1 object sinh số khi cần).

3 dạng chính:

```python
range(stop)
range(start, stop)
range(start, stop, step)
```

Ghi nhớ:

- `start` mặc định là 0.
- `stop` **không bao gồm** (giống như `[start, stop)`).
- `step` mặc định là 1.

Ví dụ:

```python
for i in range(5):
    print(i)
# 0 1 2 3 4

for i in range(1, 6):
    print(i)
# 1 2 3 4 5

for i in range(0, 10, 2):
    print(i)
# 0 2 4 6 8
```

Đảo ngược:

```python
for i in range(5, 0, -1):
    print(i)
# 5 4 3 2 1
```

---

### 6. Ví dụ thực tế nhỏ

#### 6.1. Kiểm tra số chẵn/lẻ

```python
n_str = input("Nhập số nguyên: ")

if not n_str.isdigit():
    print("Vui lòng nhập số nguyên dương!")
else:
    n = int(n_str)
    if n % 2 == 0:
        print(n, "là số chẵn")
    else:
        print(n, "là số lẻ")
```

---

#### 6.2. Tính tổng từ 1 đến n (dùng for)

```python
n = int(input("Nhập n: "))
total = 0

for i in range(1, n + 1):
    total += i

print("Tổng từ 1 đến", n, "là", total)
```

---

#### 6.3. Đoán số (while + break)

```python
SECRET = 7

while True:
    guess_str = input("Đoán số (1-10): ")
    if not guess_str.isdigit():
        print("Vui lòng nhập số!")
        continue

    guess = int(guess_str)

    if guess == SECRET:
        print("Đúng rồi!")
        break
    elif guess < SECRET:
        print("Thấp quá!")
    else:
        print("Cao quá!")
```

Giải thích nhanh:

- `while True` tạo vòng lặp vô hạn.
- `continue` khi nhập không phải số.
- `break` khi đoán đúng.

---

### 7. BÀI TẬP PHẦN 2

#### Bài 1 – So sánh 2 số

**Yêu cầu:**

- Nhập 2 số thực `a`, `b`.
- In ra:
  - `a > b`, `a < b`, hoặc `a == b`.

Gợi ý:

- Dùng `if / elif / else`.

---

#### Bài 2 – In các số chia hết cho 3 từ 1 đến 100

**Yêu cầu:**

- Dùng **for + range()**.
- In ra tất cả số chia hết cho 3 trong đoạn 1–100.

Gợi ý:

- Dùng `if i % 3 == 0`.

---

#### Bài 3 – Bảng cửu chương (for lồng nhau)

**Yêu cầu:**

- In bảng cửu chương từ 1 đến 9.

Gợi ý:

```python
for i in range(1, 10):
    for j in range(1, 10):
        print(f"{i} x {j} = {i * j}")
    print("-----------")
```

---

#### Bài 4 – Menu đơn giản (while + break)

**Yêu cầu:**

- Viết chương trình:

```text
1. Xin chào
2. Tính tổng 2 số
0. Thoát
Chọn: 
```

- Nếu chọn:
  - `1`: hỏi tên, in xin chào.
  - `2`: nhập 2 số, in tổng.
  - `0`: thoát chương trình.
  - Khác: báo lựa chọn không hợp lệ.

Gợi ý:

- Dùng `while True` + `break` để thoát.

---

### 8. Tổng kết PHẦN 2

Bạn đã:

- Nắm:
  - Toán tử số học, so sánh, logic.
  - `if / elif / else`.
  - Vòng lặp `for` (với `range`) và `while`.
  - `break`, `continue`, `pass`.
- Viết được:
  - Các chương trình đơn giản xử lý điều kiện & lặp.

Tiếp theo, sang **PHẦN 3 – HÀM & TƯ DUY CODE**, chúng ta sẽ học cách **gói logic thành hàm**, chia nhỏ chương trình, viết code sạch & dễ tái sử dụng – đây là bước cực kỳ quan trọng trước khi đi xa hơn. 

