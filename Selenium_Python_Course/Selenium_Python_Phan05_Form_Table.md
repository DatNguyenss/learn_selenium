## PHẦN 5 – LÀM VIỆC VỚI FORM & TABLE

Mục tiêu:

- Tương tác được với:
  - `input`, `textarea`.
  - `checkbox`, `radio`.
  - `select` (dropdown HTML chuẩn).
  - Table & list động.
- Kết hợp với **WebDriverWait** để tránh lỗi DOM động.

---

### 1. Input & textarea

Hầu hết thao tác với `input` / `textarea` đều qua:

- `clear()`
- `send_keys()`

Ví dụ:

```python
from selenium import webdriver
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC


def main():
    driver = webdriver.Chrome()
    wait = WebDriverWait(driver, 10)

    try:
        driver.get("https://example.com/form-demo")

        name_input = wait.until(
            EC.visibility_of_element_located((By.ID, "name"))
        )
        name_input.clear()
        name_input.send_keys("Nguyen Van A")

        description = wait.until(
            EC.visibility_of_element_located((By.ID, "description"))
        )
        description.clear()
        description.send_keys("Đây là mô tả\nnhiều dòng.")

        input("Nhấn Enter để thoát...")
    finally:
        driver.quit()


if __name__ == "__main__":
    main()
```

Lưu ý:

- `\n` trong `send_keys` tương đương xuống dòng trong `textarea`.

---

### 2. Checkbox

HTML:

```html
<input type="checkbox" id="agree" />
<label for="agree">Tôi đồng ý điều khoản</label>
```

Python:

```python
agree_checkbox = wait.until(
    EC.element_to_be_clickable((By.ID, "agree"))
)

if not agree_checkbox.is_selected():
    agree_checkbox.click()
```

Giải thích:

- `is_selected()`:
  - `True` nếu checkbox đang được tick.
- Thay vì **click bừa**, ta **kiểm tra trước** để đảm bảo trạng thái mong muốn.

---

### 3. Radio button

HTML:

```html
<input type="radio" name="gender" value="male" id="gender-male" />
<label for="gender-male">Nam</label>

<input type="radio" name="gender" value="female" id="gender-female" />
<label for="gender-female">Nữ</label>
```

Python:

```python
male_radio = wait.until(
    EC.element_to_be_clickable((By.CSS_SELECTOR, "input[name='gender'][value='male']"))
)

if not male_radio.is_selected():
    male_radio.click()
```

Radio đặc điểm:

- Các radio có cùng `name` sẽ tạo thành 1 nhóm.
- Chọn một → hủy chọn cái còn lại.

---

### 4. Select dropdown (HTML chuẩn)

HTML:

```html
<select id="country">
  <option value="">-- Chọn --</option>
  <option value="vn">Việt Nam</option>
  <option value="us">United States</option>
</select>
```

Python: dùng `Select`:

```python
from selenium.webdriver.support.ui import Select

country_select = Select(
    wait.until(EC.visibility_of_element_located((By.ID, "country")))
)

country_select.select_by_value("vn")        # chọn theo value
# country_select.select_by_visible_text("Việt Nam")  # chọn theo text hiển thị
```

Lưu ý:

- `Select` chỉ áp dụng cho **thẻ `<select>` chuẩn**.
- Nhiều UI hiện đại dùng dropdown giả (dùng `<div>`, `<li>`), khi đó không dùng `Select`, mà click như list bình thường.

---

### 5. Table & list động

Giả sử HTML:

```html
<table id="user-table">
  <thead>...</thead>
  <tbody>
    <tr>
      <td>SV001</td>
      <td>Nguyen Van A</td>
      <td>8.5</td>
    </tr>
    ...
  </tbody>
</table>
```

Đọc tất cả dòng:

```python
table = wait.until(
    EC.presence_of_element_located((By.ID, "user-table"))
)

rows = table.find_elements(By.CSS_SELECTOR, "tbody tr")

for row in rows:
    cells = row.find_elements(By.TAG_NAME, "td")
    user_id = cells[0].text
    name = cells[1].text
    score = cells[2].text
    print(user_id, name, score)
```

List động:

- Giống table nhưng dùng `div`, `li`.

Ví dụ:

```html
<ul id="item-list">
  <li class="item">Item 1</li>
  <li class="item">Item 2</li>
</ul>
```

Python:

```python
items = wait.until(
    EC.presence_of_all_elements_located((By.CSS_SELECTOR, "#item-list .item"))
)

for item in items:
    print(item.text)
```

Trường hợp “Load more”:

- Kết hợp với cách **chờ DOM update** đã học ở PHẦN 4.

---

### 6. Lỗi thường gặp với form & table

1. **Click vào label thay vì input**:
   - Nhiều UI bọc `input` trong `label`.
   - Click vào label vẫn check được checkbox, nhưng DOM có thể phức tạp → cần xem kỹ lúc inspect.

2. **Select giả (không phải `<select>`)**:
   - Dùng `Select` sẽ lỗi.
   - Cần:
     - Click để mở dropdown.
     - Chờ list xuất hiện.
     - Chọn item bằng text/XPath.

3. **Table load bằng AJAX**:
   - `driver.get()` xong, table chưa có dữ liệu.
   - Cần dùng `WebDriverWait` chờ:
     - Số dòng `> 0`.
     - Hoặc text “Loading…” biến mất.

---

### 7. BÀI TẬP PHẦN 5

1. **Form đăng ký đơn giản**:
   - Chọn 1 form đăng ký (hoặc tự dựng HTML).
   - Viết script:
     - Điền tên, email, password.
     - Chọn country (select).
     - Tick “đồng ý điều khoản”.
     - Submit.

2. **Đọc table**:
   - Chọn 1 trang có table dữ liệu (ví dụ: danh sách sản phẩm).
   - In ra:
     - Dòng đầu tiên.
     - Số lượng dòng.

3. **List động + load more**:
   - Chọn 1 trang có list có nút “xem thêm”.
   - Đếm số item trước & sau khi click, dùng `WebDriverWait` chờ số lượng tăng.

---

### 8. Tổng kết PHẦN 5

Bạn đã:

- Biết thao tác với:
  - Input, textarea.
  - Checkbox, radio.
  - Select chuẩn với `Select`.
  - Table & list động.
- Kết hợp:
  - Locator tốt.
  - WebDriverWait.

Tiếp theo (**PHẦN 6 – PHÂN TÍCH DOM & SELECTOR**), ta sẽ đào sâu cách **inspect HTML**, viết **CSS/XPath nâng cao** và chọn selector **ít gãy nhất** trong thực tế. 

