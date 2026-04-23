## PHẦN 4 – WAIT & DOM ĐỘNG (CỰC KỲ QUAN TRỌNG)

Mục tiêu:

- Hiểu vì sao **sleep là anti-pattern** trong Selenium.
- Phân biệt:
  - `time.sleep`
  - implicit wait
  - explicit wait (`WebDriverWait`)
- Biết dùng:
  - `WebDriverWait`
  - `expected_conditions` (EC)
  - Chờ element **xuất hiện**, **visible**, **clickable**.
  - Chờ DOM update sau thao tác.

> Đây là phần quyết định script của bạn **ổn định hay không**.

---

### 1. sleep vs implicit wait vs explicit wait

#### 1.1. `time.sleep` – tạm dừng cứng

```python
import time

time.sleep(3)  # dừng toàn bộ chương trình 3 giây
```

Vấn đề:

- Nếu mạng chậm → 3s **không đủ** → element chưa có → lỗi.
- Nếu mạng nhanh → 3s **thừa** → test chậm vô ích.
- Không gắn với **bất kỳ điều kiện DOM nào**.

👉 `sleep` chỉ nên dùng:

- Rất hạn chế, ví dụ:
  - Debug.
  - Trường hợp bất khả kháng (JS weird, bug…).

---

#### 1.2. Implicit wait

```python
driver.implicitly_wait(10)
```

Ý nghĩa:

- Khi `find_element`, nếu chưa thấy element:
  - Selenium sẽ **thử lại nhiều lần** trong tối đa 10 giây.
- Ẩn, áp dụng cho **mọi lệnh find_element**.

Hạn chế:

- Không kiểm soát được **điều kiện cụ thể** (chỉ chờ element tồn tại trong DOM).
- Có thể gây nhầm lẫn khi kết hợp với explicit wait.

Trong thực tế modern:

- Nhiều team **hoặc không dùng implicit**, hoặc set giá trị nhỏ (1–2s), tập trung dùng **explicit wait**.

---

#### 1.3. Explicit wait – `WebDriverWait`

Ý tưởng:

- Chờ **theo điều kiện rõ ràng**, ví dụ:
  - Element **visible**.
  - Element **clickable**.
  - Text thay đổi.

API (cơ bản):

```python
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC

wait = WebDriverWait(driver, 10)
element = wait.until(EC.visibility_of_element_located((By.ID, "username")))
```

Điểm mạnh:

- Rõ ràng:
  - Bạn đọc code là hiểu đang **chờ điều gì**.
- Chỉ áp dụng **khi cần**, cho từng thao tác.

👉 Trong giáo trình này, ta **ưu tiên explicit wait**, tránh lạm dụng `sleep` và implicit wait.

---

### 2. WebDriverWait là gì? Cách dùng chuẩn

#### 2.1. Cú pháp cơ bản

```python
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC
from selenium.webdriver.common.by import By

wait = WebDriverWait(driver, 10)  # timeout 10 giây

element = wait.until(
    EC.visibility_of_element_located((By.ID, "username"))
)
```

Giải thích:

- `WebDriverWait(driver, 10)`:
  - Tạo 1 “waiter” gắn với driver, timeout 10s.
- `until(condition)`:
  - Liên tục gọi `condition(driver)` trong tối đa 10s.
  - Nếu `condition` trả về element/True → trả về ngay.
  - Nếu hết 10s mà chưa ok → ném `TimeoutException`.
- `EC.visibility_of_element_located(locator)`:
  - Điều kiện:
    - Element tồn tại trong DOM.
    - `displayed == True` (visible).

---

### 3. Các expected_conditions hay dùng

`EC` (expected_conditions) cung cấp nhiều hàm. Quan trọng nhất:

#### 3.1. `presence_of_element_located`

```python
element = wait.until(
    EC.presence_of_element_located((By.ID, "username"))
)
```

Ý nghĩa:

- Element **có mặt trong DOM**, nhưng **chưa chắc visible**.

Khi dùng:

- Khi bạn chỉ cần biết element đã được thêm vào DOM (ví dụ: trước khi kiểm tra state khác).

---

#### 3.2. `visibility_of_element_located`

```python
element = wait.until(
    EC.visibility_of_element_located((By.ID, "username"))
)
```

Ý nghĩa:

- Element:
  - Tồn tại trong DOM.
  - `displayed == True` (người dùng thấy được).

Thường dùng:

- Trước khi `send_keys` vào input.
- Trước khi đọc text hiển thị.

---

#### 3.3. `element_to_be_clickable`

```python
element = wait.until(
    EC.element_to_be_clickable((By.ID, "login-button"))
)
element.click()
```

Ý nghĩa:

- Element:
  - Visible.
  - Enabled.

Dùng:

- Trước khi click để tránh lỗi:
  - `ElementClickInterceptedException` (bị overlay che).
  - Click khi element disabled.

---

### 4. Ví dụ: login với WebDriverWait

```python
from selenium import webdriver
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC


def main():
    driver = webdriver.Chrome()
    wait = WebDriverWait(driver, 10)

    try:
        driver.get("https://example.com/login-demo")

        # Chờ ô username visible rồi gõ
        username_input = wait.until(
            EC.visibility_of_element_located((By.ID, "username"))
        )
        username_input.clear()
        username_input.send_keys("test_user")

        # Chờ ô password visible rồi gõ
        password_input = wait.until(
            EC.visibility_of_element_located((By.ID, "password"))
        )
        password_input.clear()
        password_input.send_keys("123456")

        # Chờ nút login clickable rồi click
        login_button = wait.until(
            EC.element_to_be_clickable((By.CSS_SELECTOR, "button[type='submit']"))
        )
        login_button.click()

        # Sau khi click, chờ thông báo login xuất hiện
        message = wait.until(
            EC.visibility_of_element_located((By.ID, "login-message"))
        )
        print("Thông báo:", message.text)

        input("Nhấn Enter để thoát...")
    finally:
        driver.quit()


if __name__ == "__main__":
    main()
```

Giải thích tư duy:

- Không “find rồi làm liền”.
- Mà luôn:
  - **Chờ đúng trạng thái** rồi thao tác.
- Điều này giúp:
  - Script chịu được chậm trễ mạng / JS.
  - Ít lỗi `NoSuchElementException`, `ElementNotInteractableException`.

---

### 5. Chờ DOM update sau khi thao tác

Ví dụ:

- Bạn click nút “Load more”.
- JS sẽ thêm item mới vào list.

```python
load_more_btn = wait.until(
    EC.element_to_be_clickable((By.ID, "load-more"))
)
load_more_btn.click()

# CHỜ list cập nhật: số lượng item tăng lên
old_count = len(driver.find_elements(By.CSS_SELECTOR, ".item"))

def items_increased(driver):
    new_items = driver.find_elements(By.CSS_SELECTOR, ".item")
    return len(new_items) > old_count

wait.until(items_increased)
```

Ở đây:

- Ta tự viết condition (lambda/hàm) cho `until`.
- Khi **số lượng item tăng** → coi như DOM đã update xong.

---

### 6. Tự viết điều kiện cho WebDriverWait

Bạn không bắt buộc phải dùng EC, có thể dùng:

```python
def wait_for_text(driver):
    el = driver.find_element(By.ID, "status")
    return "Hoàn tất" in el.text


wait.until(wait_for_text)
```

Hoặc dùng lambda:

```python
wait.until(
    lambda d: "Hoàn tất" in d.find_element(By.ID, "status").text
)
```

**Cẩn thận**:

- Nếu trong lambda có `find_element`, đôi khi sẽ ném `NoSuchElementException`:
  - `WebDriverWait` sẽ **bắt exception này và thử lại**.
- Nhưng nếu bạn ném exception khác (ValueError, IndexError…), `WebDriverWait` sẽ dừng.

---

### 7. Lỗi thường gặp liên quan đến wait

#### 7.1. `TimeoutException`

```text
selenium.common.exceptions.TimeoutException: Message:
```

Nguyên nhân:

- Điều kiện trong `until` **không bao giờ thỏa mãn** trong thời gian cho phép.
- Locator sai.
- Element không bao giờ xuất hiện.

Giải pháp:

- In/log lại DOM một phần để kiểm tra:
  - Element có thật sự tồn tại không?
- Dùng DevTools test lại CSS/XPath.

---

#### 7.2. Kết hợp implicit + explicit gây rối

Nếu bạn dùng:

```python
driver.implicitly_wait(10)
wait = WebDriverWait(driver, 10)
```

- Thực tế, mỗi lần `until` gọi `find_element` bên trong:
  - **Có thể chờ implicit trước**, rồi mới chờ explicit.
- Dẫn đến thời gian chờ dài / khó dự đoán.

Khuyến nghị:

- Khi mới học:
  - Hoặc **không dùng implicit**, hoặc để giá trị nhỏ (1–2s).
  - Dồn logic chờ vào explicit wait.

---

### 8. BÀI TẬP PHẦN 4

1. **Chờ ô tìm kiếm**:
   - Mở `https://www.google.com`.
   - Dùng `WebDriverWait` chờ ô input tìm kiếm (`name="q"`) `visibility_of_element_located`.
   - Gõ 1 từ khóa, `submit`.

2. **Chờ kết quả hiển thị**:
   - Sau khi submit tìm kiếm Google:
     - Chờ vùng kết quả chính xuất hiện (ví dụ: `id="search"`).
     - In ra **tiêu đề của kết quả đầu tiên**.

3. **DOM động đơn giản**:
   - Tìm 1 trang có nút “Load more” hoặc tương tự.
   - Dùng:
     - `len(find_elements(...))` trước click.
     - Click.
     - `WebDriverWait.until` với lambda để chờ số phần tử tăng.

---

### 9. Tổng kết PHẦN 4

Bạn đã:

- Hiểu tại sao `sleep` là anti-pattern trong Selenium.
- Phân biệt implicit vs explicit wait.
- Biết dùng:
  - `WebDriverWait`.
  - `expected_conditions`: presence, visibility, clickable.
  - Tự viết condition cho DOM update.
- Bước này giúp:
  - Script Selenium **ổn định**, ít “hên xui” hơn.

Các phần sau (form, table, DOM phức tạp, nhiều tab, alert, iframe…) tất cả **đều sẽ gắn với WebDriverWait**, không bao giờ “click bừa rồi hy vọng nó chạy kịp”. 

