## PHẦN 7 – XỬ LÝ TÌNH HUỐNG THỰC TẾ

Mục tiêu:

- Làm chủ các tình huống thực tế:
  - Alert / Confirm / Prompt.
  - `iframe`.
  - Tab / window mới.
  - Scroll trang.
  - Upload / download file (ở mức cơ bản).

---

### 1. Alert / Confirm / Prompt

Các hàm JS:

- `alert("...")` – thông báo OK.
- `confirm("...")` – OK / Cancel.
- `prompt("...")` – nhập text.

Trong Selenium:

```python
from selenium.webdriver.common.alert import Alert

# Sau khi action gây ra alert
alert = Alert(driver)
print("Text alert:", alert.text)
alert.accept()   # nhấn OK
# alert.dismiss()  # nhấn Cancel (nếu có)
```

Ví dụ confirm:

```python
alert = Alert(driver)
alert.dismiss()   # tương đương nhấn Cancel
```

Prompt (nhập text):

```python
alert = Alert(driver)
alert.send_keys("some text")
alert.accept()
```

Lưu ý:

- Nên dùng `WebDriverWait` chờ alert xuất hiện:

```python
from selenium.webdriver.support import expected_conditions as EC
from selenium.webdriver.support.ui import WebDriverWait

wait = WebDriverWait(driver, 10)
wait.until(EC.alert_is_present())
alert = Alert(driver)
```

---

### 2. iframe

**iframe** = trang con được nhúng trong trang cha.

Nếu element nằm trong iframe:

- Selenium **không thấy** nếu bạn đang ở context trang cha.

Phải:

1. Tìm iframe.
2. `switch_to.frame`.
3. Làm việc bên trong.
4. `switch_to.default_content()` để quay lại trang chính.

Ví dụ:

```python
from selenium.webdriver.common.by import By

# Tìm iframe theo id / name / CSS / XPath
iframe = driver.find_element(By.ID, "my-iframe")

# Chuyển context vào iframe
driver.switch_to.frame(iframe)

# Bây giờ find_element sẽ tìm trong iframe
inner_btn = driver.find_element(By.ID, "btn-inside-iframe")
inner_btn.click()

# Quay lại trang chính
driver.switch_to.default_content()
```

Lỗi thường gặp:

- `NoSuchElementException` dù inspect thấy rõ element.
- Nguyên nhân: **quên switch vào iframe**.

---

### 3. Tab / window mới

Khi click 1 link mở tab mới:

- `driver.window_handles` – list ID của tất cả cửa sổ/tab.
- `driver.current_window_handle` – ID của tab hiện tại.
- Dùng `driver.switch_to.window(handle)` để chuyển.

Ví dụ:

```python
original_window = driver.current_window_handle

link = driver.find_element(By.LINK_TEXT, "Mở tab mới")
link.click()

wait = WebDriverWait(driver, 10)
wait.until(EC.number_of_windows_to_be(2))

for handle in driver.window_handles:
    if handle != original_window:
        driver.switch_to.window(handle)
        break

print("Title tab mới:", driver.title)

# Đóng tab mới và quay lại tab cũ
driver.close()
driver.switch_to.window(original_window)
```

---

### 4. Scroll trang

Selenium không có API scroll “thuần” cho toàn trang, thường dùng **JavaScript**:

```python
from selenium.webdriver.common.by import By
from selenium.webdriver.common.action_chains import ActionChains

driver.get("https://example.com/long-page")

# Cách 1: scroll đến cuối trang
driver.execute_script("window.scrollTo(0, document.body.scrollHeight);")

# Cách 2: scroll tới 1 element
target = driver.find_element(By.ID, "footer")
driver.execute_script("arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});", target)
```

Hoặc dùng `ActionChains`:

```python
actions = ActionChains(driver)
actions.move_to_element(target).perform()
```

Lưu ý:

- Trước khi click element nằm ngoài viewport:
  - Thường nên **scrollIntoView** trước.

---

### 5. Upload file

Nếu input là:

```html
<input type="file" id="file-input" />
```

Rất đơn giản:

```python
file_input = driver.find_element(By.ID, "file-input")
file_input.send_keys(r"C:\path\to\file.txt")
```

Vì:

- Selenium gửi đường dẫn file cho input, trình duyệt sẽ lo phần còn lại.

Lỗi thường gặp:

- Input bị ẩn (JS custom UI):
  - Cần tìm đúng **input thật** (`type="file"`).
  - Có thể phải remove `display:none` bằng JS (tùy tình huống).

---

### 6. Download file (mức cơ bản)

Hai hướng chính:

1. **Để trình duyệt tự tải**:
   - Cấu hình ChromeOptions:
     - Chỉ định thư mục download.
     - Tắt popup hỏi “Save as…”.
   - Sau đó click nút download.
   - Dùng Python kiểm tra file tồn tại trong thư mục download.

2. **Dùng requests** (khi bạn lấy được direct URL đến file):
   - Lấy link từ Selenium (href).
   - Dùng `requests.get(url)` để tải về, không cần đụng download UI.

Ví dụ ý tưởng cách (1) – sơ lược:

```python
import os
from selenium import webdriver
from selenium.webdriver.chrome.options import ChromeOptions

download_dir = r"C:\temp\downloads"

options = ChromeOptions()
prefs = {
    "download.default_directory": download_dir,
    "download.prompt_for_download": False,
    "download.directory_upgrade": True,
    "safebrowsing.enabled": True,
}
options.add_experimental_option("prefs", prefs)

driver = webdriver.Chrome(options=options)
```

Sau đó click nút download, rồi dùng Python (module `os`, `time`) để chờ file xuất hiện.

---

### 7. BÀI TẬP PHẦN 7

1. **Alert demo**:
   - Tìm 1 trang demo có nút `alert()/confirm()/prompt()` (rất nhiều trang ví dụ).
   - Viết script:
     - Click nút.
     - Dùng `WebDriverWait` chờ alert.
     - In text alert, `accept()` hoặc `dismiss()`.

2. **iframe demo**:
   - Tìm trang có nhúng 1 trang khác qua iframe (ví dụ: Google Maps, quảng cáo).
   - Viết script:
     - Switch vào iframe.
     - Click 1 element bên trong.
     - Switch về `default_content`.

3. **Tab mới**:
   - Tìm trang có link `target="_blank"`.
   - Viết script:
     - Lưu handle tab hiện tại.
     - Click link → chờ 2 tab.
     - Chuyển sang tab mới → in `title`.
     - Đóng tab mới → quay lại tab cũ.

4. **Upload**:
   - Dựng 1 file HTML đơn giản có `<input type="file">`, mở bằng `file://`.
   - Dùng Selenium để upload 1 file bất kỳ.

---

### 8. Tổng kết PHẦN 7

Bạn đã:

- Nắm được cách xử lý:
  - Alert / confirm / prompt.
  - iframe (một nguồn lỗi kinh điển).
  - Nhiều tab/window.
  - Scroll, upload file, download cơ bản.

Đây là các tình huống **hay gặp trong thực tế** khi viết tool automation hoặc test.  
Phần tiếp theo (**PHẦN 8 – ERROR & DEBUG**) sẽ giúp bạn xử lý các lỗi Selenium phổ biến (NoSuchElement, Timeout, StaleElement…) và cách debug selector, log & retry một cách bài bản. 

