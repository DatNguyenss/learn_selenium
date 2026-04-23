## PHẦN 3 – TƯƠNG TÁC TRANG WEB VỚI SELENIUM PYTHON

Mục tiêu:

- Biết cách:
  - Mở URL (`get`).
  - Tìm phần tử bằng các kiểu locator:
    - `By.ID`, `By.NAME`, `By.CLASS_NAME`, `By.TAG_NAME`, `By.CSS_SELECTOR`, `By.XPATH`.
  - Hiểu sơ bộ: **khi nào dùng CSS, khi nào dùng XPath**.
  - Thao tác:
    - `click()`, `send_keys()`, `clear()`, `submit()`.
- Luôn giải thích: **tại sao chọn locator đó**.

> Ở phần này, ta chưa dùng `WebDriverWait` sâu, nhưng sẽ dần nhắc tới – và đào rất kỹ trong PHẦN 4.

---

### 1. Chuẩn bị: import & khởi tạo driver

Để tránh lặp lại, ta dùng khung cơ bản sau cho mọi ví dụ:

```python
from selenium import webdriver
from selenium.webdriver.common.by import By


def main():
    driver = webdriver.Chrome()
    try:
        # Code tương tác sẽ nằm ở đây
        driver.get("https://example.com")

        input("Nhấn Enter để thoát...")
    finally:
        driver.quit()


if __name__ == "__main__":
    main()
```

Giải thích:

- `from selenium.webdriver.common.by import By`:
  - `By` là enum chứa các kiểu locator (`By.ID`, `By.CSS_SELECTOR`, …).
- Mọi lần tìm element sẽ dạng:

```python
driver.find_element(By.ID, "some-id")
```

---

### 2. Mở URL – `get`

```python
driver.get("https://www.python.org")
print("Title:", driver.title)
print("URL:", driver.current_url)
```

**Lưu ý quan trọng**:

- `get()` không đảm bảo JS/AJAX chạy xong hoàn toàn.
- Vì vậy:
  - Sau này khi thao tác với element, ta **sẽ không click/gõ ngay** sau `get`, mà dùng **WebDriverWait**.

---

### 3. Tìm phần tử – các loại locator

API:

- **Một phần tử**:

```python
element = driver.find_element(By.[LOẠI], "giá trị")
```

- **Nhiều phần tử**:

```python
elements = driver.find_elements(By.[LOẠI], "giá trị")
```

Nếu không tìm được:

- `find_element` → `NoSuchElementException`.
- `find_elements` → trả về **list rỗng**.

#### 3.1. By.ID

HTML:

```html
<input id="username" type="text">
```

Python:

```python
username_input = driver.find_element(By.ID, "username")
```

Khi nào dùng:

- `id` là **unique**, **ổn định** → ưu tiên hàng đầu.

---

#### 3.2. By.NAME

HTML:

```html
<input name="password" type="password">
```

Python:

```python
password_input = driver.find_element(By.NAME, "password")
```

Lưu ý:

- Có thể có nhiều element chung name → `find_element` lấy **phần tử đầu tiên**.
- Dùng tốt trong form submit truyền thống.

---

#### 3.3. By.CLASS_NAME

HTML:

```html
<button class="btn btn-primary login-btn">Đăng nhập</button>
```

Python:

```python
login_btn = driver.find_element(By.CLASS_NAME, "login-btn")
```

⚠️ LỖI THƯỜNG GẶP:

- `By.CLASS_NAME` **chỉ nhận 1 class**, không phải chuỗi nhiều class.

Sai:

```python
driver.find_element(By.CLASS_NAME, "btn btn-primary")  # Sai
```

Đúng:

- Sử dụng 1 class đặc trưng (`login-btn`), hoặc dùng **CSS_SELECTOR**.

---

#### 3.4. By.TAG_NAME

Ít dùng đơn lẻ, chủ yếu:

- Lấy tất cả `a`, `input`, `img`, ….

Ví dụ:

```python
links = driver.find_elements(By.TAG_NAME, "a")
print("Số link trên trang:", len(links))
```

---

#### 3.5. By.CSS_SELECTOR

CSS selector = cách mô tả element bằng cú pháp CSS.

Ví dụ HTML:

```html
<input id="email" class="form-control input-sm" name="email">
``>

CSS selector:

- `#email` – theo id.
- `.form-control` – theo class.
- `input.form-control.input-sm` – tag + nhiều class.
- `input[name='email']` – theo attribute.

Python:

```python
email_input = driver.find_element(By.CSS_SELECTOR, "#email")
# hoặc
email_input = driver.find_element(By.CSS_SELECTOR, "input[name='email']")
```

Khi nào dùng CSS:

- Selector không quá phức tạp.
- Hầu hết các trường hợp tìm theo class/attribute/structure đơn giản → CSS rất mạnh và ngắn gọn.

---

#### 3.6. By.XPATH

XPath = ngôn ngữ query cây DOM (XML/HTML).

Ví dụ HTML:

```html
<form id="login-form">
  <input type="text" name="username">
  <input type="password" name="password">
  <button type="submit">Đăng nhập</button>
</form>
```

XPath:

- `//input[@name='username']`
- `//form[@id='login-form']//button[@type='submit']`
- `//button[text()='Đăng nhập']`

Python:

```python
username_input = driver.find_element(By.XPATH, "//input[@name='username']")
login_button = driver.find_element(By.XPATH, "//button[text()='Đăng nhập']")
```

Khi nào dùng XPath:

- Cần:
  - Truy từ cha sang con nhiều tầng.
  - Dùng điều kiện phức tạp (`contains()`, `starts-with()`, `text()`…).
  - Chọn element dựa trên text hiển thị.

---

### 4. Khi nào dùng CSS, khi nào dùng XPath? (tư duy thực tế)

**Ưu tiên đơn giản**:

1. `By.ID` nếu có `id` đẹp, ổn định.
2. `By.NAME` nếu form truyền thống.
3. **CSS_SELECTOR** cho đa số trường hợp:
   - Dễ viết, nhanh.
4. XPath khi:
   - Cần dựa trên text.
   - Cần logic phức tạp (quan hệ cha-con-phụ).

**Đừng**:

- Dùng XPath tuyệt đối copy từ DevTools dạng:

```xpath
/html/body/div[2]/div[3]/form/input[1]
```

- Rất dễ gãy khi UI thay đổi nhẹ.

Thay vào đó:

- Viết XPath **tương đối**, bám theo:
  - `id`, `name`, `class`, `text`.
  - Cấu trúc ngữ nghĩa (`//form[@id='login']//input[@name='username']`).

---

### 5. Thao tác cơ bản: `click()`, `send_keys()`, `clear()`, `submit()`

Giả sử ta có form login demo:

```python
from selenium import webdriver
from selenium.webdriver.common.by import By


def main():
    driver = webdriver.Chrome()
    try:
        driver.get("https://example.com/login-demo")

        # 1. Tìm ô username theo ID
        username_input = driver.find_element(By.ID, "username")
        username_input.clear()                 # xóa nội dung cũ
        username_input.send_keys("test_user")  # gõ username

        # 2. Tìm ô password theo NAME
        password_input = driver.find_element(By.NAME, "password")
        password_input.clear()
        password_input.send_keys("123456")

        # 3. Tìm nút login theo CSS
        login_button = driver.find_element(By.CSS_SELECTOR, "button[type='submit']")
        login_button.click()  # click nút

        input("Nhấn Enter để thoát...")
    finally:
        driver.quit()


if __name__ == "__main__":
    main()
```

Giải thích:

- `clear()`:
  - Xóa text hiện tại trong input (nếu có).
- `send_keys()`:
  - Gửi chuỗi ký tự như người gõ.
- `click()`:
  - Click chuột trái vào element.

---

#### 5.1. `submit()`

- Một số form cho phép:
  - Gọi `element.submit()` trên 1 input bên trong form.

Ví dụ:

```python
search_input = driver.find_element(By.NAME, "q")
search_input.send_keys("Selenium Python")
search_input.submit()
```

Tuy nhiên:

- Nhiều trang modern JS không dùng form submit truyền thống.
- Thường bạn sẽ **click nút search** thay vì `submit()`.

---

### 6. Lỗi thường gặp khi find element & thao tác

#### 6.1. `NoSuchElementException`

Nguyên nhân:

- Locator sai.
- DOM chưa load xong.

Tạm thời (trước khi có WebDriverWait), bạn có thể:

- Thêm `time.sleep(1-2)` **chỉ để debug tạm thời**, nhưng:
  - KHÔNG dùng sleep cho giải pháp cuối.
  - Sau này ta sẽ thay bằng `WebDriverWait`.

Khi gặp lỗi:

1. Mở DevTools, dùng **Ctrl+F** tìm lại CSS/XPath.
2. Kiểm tra có `iframe` không (nếu element nằm trong iframe, phải `switch_to.frame`).
3. Đợi đến PHẦN 4 để dùng explicit wait đúng cách.

---

#### 6.2. Locator quá chung chung

Ví dụ:

```python
driver.find_element(By.CLASS_NAME, "btn").click()
```

Khi trên trang có rất nhiều nút `.btn`, bạn đang click **nút đầu tiên**:

- Có thể là nút không mong muốn.
- Dẫn tới automation “chạy mà sai”, khó debug.

Giải pháp:

- Dùng locator **đặc trưng hơn**:
  - `button.login-btn` (CSS).
  - `//button[text()='Đăng nhập']` (XPath).

---

### 7. BÀI TẬP PHẦN 3

> Bạn nên chọn 1 trang demo đơn giản (ví dụ: trang login bất kỳ, hoặc tự dựng nhỏ với HTML tĩnh) để luyện.

1. **Tìm element bằng nhiều cách**:
   - Lấy một ô input (ví dụ username) và:
     - Tìm bằng `By.ID`.
     - Tìm bằng `By.NAME`.
     - Tìm bằng `By.CSS_SELECTOR`.
     - Tìm bằng `By.XPATH`.
   - Ghi chú lại: locator nào ngắn, dễ hiểu, ít gãy nhất.

2. **Login giả lập**:
   - Viết script:
     - Mở trang login.
     - Điền username/password.
     - Click nút login.
   - Chỉ dùng 1-2 locator “đẹp” (ví dụ: 1 CSS, 1 XPath).

3. **So sánh CSS & XPath**:
   - Tìm 1 nút bất kỳ.
   - Viết:
     - 1 CSS selector.
     - 1 XPath tương đối.
   - Tự trả lời:
     - Cái nào bạn thấy rõ nghĩa hơn?

---

### 8. Tổng kết PHẦN 3

Bạn đã học:

- Cách:
  - Mở URL.
  - Tìm element bằng `ID`, `NAME`, `CLASS_NAME`, `TAG_NAME`, `CSS_SELECTOR`, `XPATH`.
  - Khi nào ưu tiên CSS, khi nào cần XPath.
  - Thao tác cơ bản: `click`, `send_keys`, `clear`, `submit`.
- Nhận diện:
  - Locator xấu, dễ gãy.
  - Lỗi find element phổ biến.

Từ đây, mỗi thao tác sẽ dần gắn với **WebDriverWait** (PHẦN 4) để xử lý DOM động một cách **ổn định**, thay vì “click bừa rồi gặp lỗi”. 

