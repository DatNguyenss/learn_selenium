## PHẦN 2 – CÀI ĐẶT & KHỞI ĐỘNG SELENIUM PYTHON

Mục tiêu:

- Cài Selenium bằng `pip`.
- Chuẩn bị ChromeDriver với version tương thích.
- Khởi tạo `WebDriver` trong Python.
- Hiểu & dùng `ChromeOptions` cơ bản.
- Mở / đóng trình duyệt **an toàn**, tránh leak process.

> Ở phần này mình sẽ giải thích **từng khối code**, bạn chỉ cần làm theo và quan sát.

---

### 1. Cài Selenium bằng pip

Yêu cầu:

- Đã cài Python 3.
- Nên làm trong **virtual environment (venv)** (xem lại giáo trình Python core).

Trong terminal (đã activate venv nếu có):

```bash
pip install selenium
```

Kiểm tra:

```bash
pip show selenium
```

Sẽ thấy thông tin version, location, v.v.

---

### 2. Cài Chrome & ChromeDriver

#### 2.1. Cài Chrome

- Đảm bảo bạn đã cài **Google Chrome** bản mới nhất.
- Kiểm tra version:
  - Vào `chrome://version`.
  - Ghi lại số version (ví dụ: 120.x.x).

#### 2.2. ChromeDriver

Selenium 4.6+ (thường) đã hỗ trợ **Selenium Manager**:

- Trong nhiều trường hợp bạn chỉ cần:

```python
from selenium import webdriver

driver = webdriver.Chrome()
```

- Selenium sẽ tự tìm / tải driver phù hợp.

Tuy nhiên:

- Ở thực tế, đôi khi bạn vẫn phải xử lý version driver thủ công nếu dùng môi trường đặc biệt.
- Quan trọng là hiểu: **driver phải tương thích với version Chrome**.

Lỗi điển hình nếu lệch version:

- `SessionNotCreatedException: This version of ChromeDriver only supports Chrome version XX`.

👉 Nếu gặp lỗi này:

- Update Chrome.
- Update Selenium.
- Hoặc tải đúng ChromeDriver version tương ứng (từ trang chính thức của Chromium) – chỉ khi Selenium Manager không xử lý được.

---

### 3. Khởi tạo WebDriver cơ bản

Tạo file `basic_start.py`:

```python
from selenium import webdriver


def main():
    # 1. Khởi tạo WebDriver cho Chrome
    driver = webdriver.Chrome()

    # 2. Mở thử 1 trang web
    driver.get("https://www.google.com")

    # 3. In tiêu đề trang
    print("Title:", driver.title)

    # 4. Đợi người dùng nhấn Enter rồi đóng
    input("Nhấn Enter để đóng trình duyệt...")

    # 5. Đóng trình duyệt và giải phóng WebDriver
    driver.quit()


if __name__ == "__main__":
    main()
```

Giải thích:

- `webdriver.Chrome()`:
  - Tạo 1 instance WebDriver điều khiển Chrome.
- `driver.get(url)`:
  - Điều hướng tới URL.
- `driver.title`:
  - Lấy title của tab hiện tại.
- `driver.quit()`:
  - Đóng toàn bộ cửa sổ do driver mở.
  - Giải phóng process ChromeDriver + Chrome.

**Tuyệt đối không quên `quit()`**:

- Nếu quên, sẽ có nhiều process `chromedriver.exe`/`chrome.exe` chạy nền.
- Dẫn tới lỗi file bị lock / không tạo driver mới được.

---

### 4. ChromeOptions & cấu hình trình duyệt

`ChromeOptions` cho phép:

- Chạy **headless** (không hiện cửa sổ).
- Thêm argument cấu hình (user-agent, tắt extension, v.v.).

Ví dụ file `start_with_options.py`:

```python
from selenium import webdriver
from selenium.webdriver.chrome.options import ChromeOptions


def main():
    # 1. Tạo ChromeOptions
    options = ChromeOptions()

    # 2. Ví dụ: chạy headless (không giao diện)
    #    Khi mới học bạn có thể để comment dòng này để thấy trình duyệt.
    # options.add_argument("--headless=new")

    # 3. Thiết lập kích thước cửa sổ cho headless (nếu dùng)
    options.add_argument("--window-size=1280,720")

    # 4. Khởi tạo WebDriver với options
    driver = webdriver.Chrome(options=options)

    try:
        driver.get("https://www.python.org")
        print("Title:", driver.title)
        input("Nhấn Enter để đóng...")
    finally:
        # 5. Đảm bảo luôn quit, kể cả khi có lỗi
        driver.quit()


if __name__ == "__main__":
    main()
```

Giải thích:

- `try/finally`:
  - Đảm bảo `quit()` luôn được gọi.
  - Kể cả khi `get()` lỗi hay code giữa chừng bị exception.
- `--headless=new`:
  - Chạy Chrome không giao diện (sẽ dùng nhiều khi chạy tool / server).

---

### 5. Mở / đóng trình duyệt an toàn – anti-pattern cần tránh

#### 5.1. Sai lầm: không dùng `try/finally`

```python
driver = webdriver.Chrome()
driver.get("https://example.com")

# Nếu ở đây code sinh lỗi (exception)
# thì driver.quit() bên dưới sẽ KHÔNG được gọi

driver.quit()
```

Hậu quả:

- Rò rỉ process.
- Nhiều ChromeDriver chạy nền.

Giải pháp:

```python
driver = webdriver.Chrome()
try:
    driver.get("https://example.com")
    # ... các thao tác khác ...
finally:
    driver.quit()
```

Hoặc bao vào hàm `main()` như ví dụ trên.

---

#### 5.2. Phân biệt `quit()` vs `close()`

- `driver.close()`:
  - Đóng **tab hiện tại**.
  - Nếu còn tab khác, session vẫn tồn tại.
- `driver.quit()`:
  - Đóng **tất cả** cửa sổ.
  - Kết thúc session WebDriver.

Quy tắc đơn giản:

- Khi kết thúc script → **luôn dùng `quit()`**.
- `close()` chỉ dùng khi bạn quản lý nhiều tab thủ công (nâng cao).

---

### 6. Lỗi thường gặp ở giai đoạn cài đặt & khởi động

#### 6.1. Không tìm thấy ChromeDriver / version mismatch

Thông báo kiểu:

- `selenium.common.exceptions.SessionNotCreatedException: This version of ChromeDriver only supports Chrome version XX`

Nguyên nhân:

- ChromeDriver không khớp version với Chrome.
- Hoặc Selenium quá cũ, không có Selenium Manager.

Hướng xử lý:

- Cập nhật:

```bash
pip install --upgrade selenium
```

- Cập nhật Chrome lên bản mới.
- Nếu vẫn lỗi, có thể:
  - Tải ChromeDriver tương ứng từ trang chính thức.
  - Truyền đường dẫn driver vào `webdriver.Chrome()` (trường hợp đặc biệt).

---

#### 6.2. Lỗi khi import Selenium

```text
ModuleNotFoundError: No module named 'selenium'
```

Nguyên nhân:

- Chưa `pip install selenium`.
- Hoặc cài vào Python khác với Python bạn đang chạy.

Giải pháp:

- Kiểm tra:

```bash
python --version
pip --version
```

- Đảm bảo `pip` của đúng Python đang dùng (nên dùng venv).

---

### 7. BÀI TẬP PHẦN 2

1. **Hello Selenium**:
   - Viết script:
     - Mở `https://www.google.com`.
     - In:
       - `driver.title`
       - `driver.current_url`
     - Nhấn Enter để thoát, sau đó `quit()`.

2. **Headless test**:
   - Chỉnh lại script:
     - Thêm `--headless=new`.
     - Chạy lại, xác nhận:
       - Không thấy cửa sổ Chrome.
       - Vẫn in được title.

3. **Lỗi ChromeDriver**:
   - (Nếu có thể) thử cố tình dùng bản Selenium cũ hơn, hoặc ChromeDriver cũ:
     - Ghi lại thông báo lỗi.
     - Tự phân tích: lỗi này nói gì? Và cách fix là gì?

---

### 8. Tổng kết PHẦN 2

Bạn đã:

- Cài Selenium bằng `pip`.
- Hiểu vai trò của ChromeDriver & version tương thích.
- Viết được script:
  - Khởi tạo `WebDriver`.
  - Mở URL.
  - Đóng trình duyệt đúng cách bằng `quit()` (bao trong `try/finally`).
- Làm quen với `ChromeOptions` để chạy headless.

Phần tiếp theo (**PHẦN 3 – TƯƠNG TÁC TRANG WEB**) ta sẽ học cách **find element** (ID, CSS, XPath…), `click`, `send_keys`, và bàn rất kỹ về “vì sao chọn selector này mà không phải selector khác”. 

