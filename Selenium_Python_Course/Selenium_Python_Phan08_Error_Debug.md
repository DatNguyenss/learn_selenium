## PHẦN 8 – ERROR & DEBUG TRONG SELENIUM PYTHON

Mục tiêu:

- Hiểu & xử lý các lỗi Selenium phổ biến:
  - `NoSuchElementException`
  - `TimeoutException`
  - `StaleElementReferenceException`
- Biết cách:
  - Debug selector (CSS/XPath).
  - Log thông tin hữu ích.
  - Retry một cách có kiểm soát.

---

### 1. NoSuchElementException

```text
selenium.common.exceptions.NoSuchElementException: Message: no such element...
```

Nguyên nhân:

- Locator sai / quá chung chung.
- DOM chưa load xong.
- Element nằm trong iframe mà bạn chưa switch.

Quy trình debug:

1. **Kiểm tra locator**:
   - Mở DevTools → tab Elements.
   - `Ctrl+F`:
     - Dán CSS/XPath của bạn.
     - Kiểm tra có trúng đúng element không.
2. **Kiểm tra timing**:
   - Element xuất hiện **sau** khi bạn click / scroll?
   - Nếu có → dùng `WebDriverWait`:
     - `visibility_of_element_located` hoặc `presence_of_element_located`.
3. **Kiểm tra iframe**:
   - DOM có thẻ `<iframe>` bao quanh element?
   - Nếu có → bắt buộc `switch_to.frame`.

Anti-pattern:

- Thấy lỗi là **thêm `time.sleep(3)` bừa bãi**:
  - Có thể tạm hết lỗi, nhưng không ổn định.
  - Về lâu dài → test/tool chậm, khó debug.

---

### 2. TimeoutException

```text
selenium.common.exceptions.TimeoutException: Message:
```

Xảy ra khi:

- `WebDriverWait.until(condition)` chờ quá thời gian mà điều kiện **không bao giờ đúng**.

Ví dụ:

```python
wait.until(
    EC.visibility_of_element_located((By.ID, "login-message"))
)
```

Nếu `#login-message` không xuất hiện hoặc locator sai → `TimeoutException`.

Debug:

1. In/inspect DOM tại thời điểm đó:
   - Dùng `driver.page_source` (cẩn thận, dài).
2. Thử tìm element **bằng tay** trên DevTools:
   - Có tồn tại không?
3. Xem lại logic:
   - Thao tác trước đó có chắc chắn dẫn đến element đó không?

---

### 3. StaleElementReferenceException

```text
selenium.common.exceptions.StaleElementReferenceException: Message: stale element reference: element is not attached to the page document
```

Ý nghĩa:

- Bạn đang giữ 1 biến `element` trỏ tới 1 node trong DOM cũ.
- DOM đã reload / JS đã thay thế node đó.
- Element cũ không còn gắn vào DOM → “stale”.

Ví dụ:

```python
row = driver.find_element(By.CSS_SELECTOR, ".row")
# Sau đó trang reload / JS update lại khu vực này
print(row.text)  # StaleElementReferenceException
```

Giải pháp:

- **Không giữ element quá lâu**.
- Sau khi DOM thay đổi:
  - **Tìm lại** element:

```python
def get_rows():
    return driver.find_elements(By.CSS_SELECTOR, ".row")

rows = get_rows()
...
# DOM update
rows = get_rows()  # lấy lại
```

Hoặc dùng `WebDriverWait`:

```python
from selenium.common.exceptions import StaleElementReferenceException

def wait_for_row_text_change(driver, locator, old_text):
    def _condition(d):
        try:
            el = d.find_element(*locator)
            return el.text != old_text
        except StaleElementReferenceException:
            return True  # DOM đã thay, coi như text đổi
    return WebDriverWait(driver, 10).until(_condition)
```

---

### 4. Cách debug selector

1. **Dùng DevTools**:
   - Ctrl+F trong tab Elements:
     - Gõ CSS/XPath.
     - Đảm bảo:
       - Không quá nhiều match.
       - Trúng đúng element mong muốn.
2. **In selector khi lỗi**:

```python
locator = (By.CSS_SELECTOR, "#login-form input[name='username']")
try:
    username = driver.find_element(*locator)
except NoSuchElementException:
    print("Không tìm thấy element với locator:", locator)
    raise
```

3. **In context DOM** (chỉ khi cần):
   - Không nên in toàn bộ `page_source` nếu trang rất lớn.
   - Có thể in 1 phần: html cha chứa element nếu bạn tìm được.

---

### 5. Log & retry (mức cơ bản)

#### 5.1. Logging đơn giản

```python
import logging

logging.basicConfig(
    level=logging.INFO,
    format="%(asctime)s [%(levelname)s] %(message)s",
)

logger = logging.getLogger(__name__)
```

Trong code:

```python
logger.info("Mở trang login")
driver.get("https://example.com/login-demo")

logger.info("Điền username")
username.send_keys("test_user")
```

Log giúp:

- Biết script đang dừng ở bước nào khi lỗi.

---

#### 5.2. Retry đơn giản có kiểm soát

Ví dụ: click nút nhưng đôi khi bị overlay che:

```python
from selenium.common.exceptions import ElementClickInterceptedException
import time


def click_with_retry(driver, locator, max_retry=3):
    for attempt in range(1, max_retry + 1):
        try:
            element = WebDriverWait(driver, 10).until(
                EC.element_to_be_clickable(locator)
            )
            element.click()
            return
        except ElementClickInterceptedException as e:
            print(f"Click bị chặn (lần {attempt}/{max_retry}):", e)
            time.sleep(1)
    raise Exception("Không thể click sau khi retry")
```

Sử dụng:

```python
click_with_retry(driver, (By.ID, "btnSubmit"))
```

Tư duy:

- Retry có giới hạn (3 lần).
- Mỗi lần có log.
- Vẫn dùng `WebDriverWait` bên trong.

---

### 6. BÀI TẬP PHẦN 8

1. **Cố tình gây lỗi NoSuchElement**:
   - Dùng 1 selector sai.
   - Quan sát lỗi.
   - Sửa lại selector bằng cách test trong DevTools.

2. **Cố tình gây TimeoutException**:
   - Dùng `WebDriverWait` chờ 1 element **không tồn tại**.
   - In ra thông báo rõ ràng khi bắt `TimeoutException`.

3. **Giả lập StaleElement**:
   - Tìm 1 element.
   - Reload trang (`driver.refresh()`).
   - Thử dùng lại element cũ → xem lỗi.
   - Sửa lại code để tìm lại element sau khi refresh.

4. **Thêm log & retry**:
   - Chọn 1 thao tác click / send_keys quan trọng.
   - Bọc nó bằng hàm có log + retry tương tự ví dụ trên.

---

### 7. Tổng kết PHẦN 8

Bạn đã:

- Hiểu gốc rễ các lỗi Selenium phổ biến:
  - Không thấy element.
  - Chờ mãi không được.
  - Element bị stale do DOM đổi.
- Biết cách:
  - Debug selector bằng DevTools.
  - Log luồng thực thi.
  - Retry có kiểm soát cho thao tác “nhạy cảm”.

Sau phần này, bạn đã sẵn sàng cho **PHẦN 9 – TOOL AUTOMATION THỰC TẾ**: auto login, auto typing, crawl dữ liệu đơn giản, tổ chức code thành hàm/class rõ ràng và đóng driver sạch sẽ. 

