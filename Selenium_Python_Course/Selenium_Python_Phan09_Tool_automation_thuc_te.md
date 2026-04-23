## PHẦN 9 – TOOL AUTOMATION THỰC TẾ VỚI SELENIUM PYTHON

Mục tiêu:

- Áp dụng toàn bộ kiến thức:
  - Khởi tạo driver an toàn.
  - WebDriverWait.
  - Selector tốt.
  - Form, table, DOM động.
- Xây dựng các luồng thực tế:
  - Auto login website.
  - Auto typing (ví dụ 10fastfingers-like).
  - Auto crawl dữ liệu đơn giản.
  - Tổ chức code bằng **hàm & class** (Page Object style đơn giản).
  - Clean up & close driver đúng cách.

> Ở đây mình đưa cấu trúc & ví dụ tổng quát; bạn nên chọn 1 website cụ thể (demo hoặc nội bộ) để thật sự code theo.

---

### 1. Khung chương trình chuẩn

Tạo file `main.py` với khung:

```python
from selenium import webdriver
from selenium.webdriver.chrome.options import ChromeOptions


def create_driver(headless: bool = False) -> webdriver.Chrome:
    options = ChromeOptions()
    if headless:
        options.add_argument("--headless=new")
        options.add_argument("--window-size=1280,720")
    driver = webdriver.Chrome(options=options)
    driver.maximize_window()
    return driver


def main():
    driver = create_driver(headless=False)
    try:
        # Gọi các luồng automation ở đây
        ...
    finally:
        driver.quit()


if __name__ == "__main__":
    main()
```

Tư duy:

- Có 1 hàm tạo driver riêng → dễ cấu hình headless, options.
- `try/finally` đảm bảo luôn `quit()`.

---

### 2. Auto login website – luồng mẫu

Giả sử trang login có:

- `id="username"`, `id="password"`, `id="login-button"`.
- `id="login-message"` hiển thị kết quả.

Ta viết 1 **hàm login**:

```python
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC


def login(driver, base_url: str, username: str, password: str, timeout: int = 10) -> bool:
    wait = WebDriverWait(driver, timeout)

    driver.get(f"{base_url}/login")

    user_input = wait.until(
        EC.visibility_of_element_located((By.ID, "username"))
    )
    user_input.clear()
    user_input.send_keys(username)

    pass_input = wait.until(
        EC.visibility_of_element_located((By.ID, "password"))
    )
    pass_input.clear()
    pass_input.send_keys(password)

    login_button = wait.until(
        EC.element_to_be_clickable((By.ID, "login-button"))
    )
    login_button.click()

    # chờ message xuất hiện
    message = wait.until(
        EC.visibility_of_element_located((By.ID, "login-message"))
    )
    text = message.text.lower()
    print("Kết quả login:", text)

    return "thành công" in text or "success" in text
```

Sử dụng trong `main()`:

```python
def main():
    driver = create_driver(headless=False)
    try:
        ok = login(driver, "https://example.com", "user1", "pass1")
        if not ok:
            print("Login thất bại, dừng tool.")
            return

        # Nếu login OK, thực hiện bước tiếp theo...
        ...
    finally:
        driver.quit()
```

Ở đây bạn thấy:

- Mọi thao tác đều qua **WebDriverWait**.
- Không có `sleep` vô lý.

---

### 3. Auto typing – ví dụ kiểu 10fastfingers (ý tưởng)

**Lưu ý**: hãy dùng trang demo hoặc trang bạn được phép test.

Ý tưởng:

1. Mở trang.
2. Lấy danh sách từ cần gõ.
3. Tìm ô input.
4. Dùng `send_keys` để gõ từng từ + `SPACE`.

Pseudocode:

```python
words = driver.find_elements(By.CSS_SELECTOR, ".word")
input_box = driver.find_element(By.ID, "input")

for w in words:
    word = w.text
    input_box.send_keys(word + " ")
```

Để “giả lập người thật”:

- Thêm delay nhỏ giữa các từ:

```python
import time
import random

for w in words:
    word = w.text
    input_box.send_keys(word + " ")
    time.sleep(random.uniform(0.05, 0.2))  # tránh quá đều & quá nhanh
```

Nhớ:

- Đây chỉ là ví dụ kỹ thuật, không dùng để spam / phá hoại.

---

### 4. Auto crawl dữ liệu đơn giản

Ví dụ: crawl danh sách sản phẩm từ 1 trang list (được phép).

Luồng:

1. Mở URL list.
2. Đợi list xuất hiện.
3. Duyệt từng item:
   - Lấy tên, giá, link.
4. Ghi ra file CSV / JSON.

Ví dụ rút gọn:

```python
import csv
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC


def crawl_products(driver, url: str, output_file: str):
    wait = WebDriverWait(driver, 10)
    driver.get(url)

    items = wait.until(
        EC.presence_of_all_elements_located((By.CSS_SELECTOR, ".product-item"))
    )

    rows = []
    for item in items:
        name_el = item.find_element(By.CSS_SELECTOR, ".product-name")
        price_el = item.find_element(By.CSS_SELECTOR, ".product-price")
        link_el = item.find_element(By.CSS_SELECTOR, "a")

        rows.append({
            "name": name_el.text.strip(),
            "price": price_el.text.strip(),
            "url": link_el.get_attribute("href"),
        })

    with open(output_file, "w", encoding="utf-8", newline="") as f:
        writer = csv.DictWriter(f, fieldnames=["name", "price", "url"])
        writer.writeheader()
        writer.writerows(rows)

    print(f"Đã lưu {len(rows)} sản phẩm vào {output_file}")
```

Áp dụng:

```python
def main():
    driver = create_driver(headless=True)
    try:
        crawl_products(driver, "https://example.com/products", "products.csv")
    finally:
        driver.quit()
```

---

### 5. Tổ chức tool bằng hàm & class (Page Object đơn giản)

Bạn có thể tách:

- `pages/login_page.py`
- `pages/dashboard_page.py`
- `utils/browser.py`

Ví dụ `pages/login_page.py`:

```python
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC


class LoginPage:
    def __init__(self, driver, timeout=10):
        self.driver = driver
        self.wait = WebDriverWait(driver, timeout)

    def open(self, base_url: str):
        self.driver.get(f"{base_url}/login")

    def login(self, username: str, password: str) -> bool:
        user_input = self.wait.until(
            EC.visibility_of_element_located((By.ID, "username"))
        )
        user_input.clear()
        user_input.send_keys(username)

        pass_input = self.wait.until(
            EC.visibility_of_element_located((By.ID, "password"))
        )
        pass_input.clear()
        pass_input.send_keys(password)

        login_button = self.wait.until(
            EC.element_to_be_clickable((By.ID, "login-button"))
        )
        login_button.click()

        message = self.wait.until(
            EC.visibility_of_element_located((By.ID, "login-message"))
        )
        text = message.text.lower()
        return "success" in text or "thành công" in text
```

`main.py`:

```python
from selenium import webdriver
from pages.login_page import LoginPage


def main():
    driver = webdriver.Chrome()
    try:
        login_page = LoginPage(driver)
        login_page.open("https://example.com")

        if not login_page.login("user1", "pass1"):
            print("Login fail")
            return

        print("Login OK, tiếp tục làm việc...")
        # TODO: gọi các page khác
    finally:
        driver.quit()


if __name__ == "__main__":
    main()
```

Lợi ích:

- Code trong `main` ít lặp, dễ đọc.
- Logic selector nằm trong từng `Page` → dễ chỉnh sửa khi UI đổi.

---

### 6. Clean up & close driver đúng cách

Checklist:

- Luôn bao driver trong `try/finally` / context manager custom.
- Cẩn thận với:
  - Thread / multiprocess (nâng cao).
  - Nhiều driver song song → mỗi driver phải được `quit()`.
- Khi tool kết thúc:
  - Không nên để bất kỳ cửa sổ Chrome nào còn mở.
  - Kiểm tra Task Manager nếu cần.

---

### 7. BÀI TẬP PHẦN 9

1. **Tool login nhiều account**:
   - Đọc danh sách account từ file (CSV/JSON).
   - Với mỗi account:
     - Mở trang login.
     - Thử login.
     - Ghi kết quả (OK/FAIL, lý do) ra file log.

2. **Mini-crawler**:
   - Chọn 1 trang list (được phép crawl).
   - Crawl:
     - Tên.
     - Giá.
     - Link chi tiết.
   - Lưu ra CSV.

3. **Tool gõ text demo**:
   - Chọn 1 trang có input text dài.
   - Viết script gõ từng ký tự với delay ngẫu nhiên.
   - Đảm bảo:
     - Không spam trang thật.
     - Chỉ dùng demo / local.

4. **Refactor thành Page Object**:
   - Lấy 1 trong các tool trên.
   - Chuyển logic thành class Page (LoginPage, ProductListPage, …).

---

### 8. Tổng kết PHẦN 9 & LỘ TRÌNH SELENIUM PYTHON

Sau khi hoàn thành:

- Bạn đã:
  - Hiểu Selenium & WebDriver hoạt động ra sao.
  - Khởi tạo & cấu hình Chrome bằng Python.
  - Tìm phần tử bằng selector chuẩn (CSS/XPath).
  - Xử lý DOM động với WebDriverWait.
  - Làm việc với form, table, iframe, tab, alert, scroll, upload.
  - Debug các lỗi thường gặp.
  - Viết được tool automation nhỏ, có cấu trúc hàm/class, đóng driver sạch.

Từ đây, bạn có thể:

- Áp dụng Selenium Python cho:
  - Test automation (pytest, unittest).
  - Web scraping cấp độ UI (khi requests không đủ).
  - Tool nội bộ hỗ trợ công việc.
- Nếu bạn muốn, mình có thể cùng bạn thiết kế chi tiết **1 tool thực tế** dựa trên 1 website bạn chỉ định (login, điền form, crawl data) và refactor theo Page Object + logging + cấu hình. 

