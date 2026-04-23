## PHẦN 6 – PHÂN TÍCH DOM & SELECTOR

Mục tiêu:

- Biết **inspect trang web đúng cách**.
- Đọc được **cấu trúc HTML** quan trọng cho Selenium.
- Viết:
  - CSS selector nâng cao.
  - XPath nâng cao.
- Biết tránh **selector dễ gãy**.

---

### 1. Inspect trang web đúng cách

Trên Chrome:

1. Mở trang web.
2. Chuột phải → **Inspect** (hoặc F12).
3. Tab **Elements**:
   - Hiển thị HTML/DOM.
   - Khi di chuột vào 1 node → vùng tương ứng trên trang được highlight.

Tips:

- Dùng **icon mũi tên** (Select element) trên DevTools:
  - Click icon → đưa chuột lên element trên trang → click → DevTools nhảy đến node DOM tương ứng.
- Dùng **Ctrl+F** trong tab Elements:
  - Có thể search theo:
    - Plain text.
    - CSS selector.
    - XPath.

---

### 2. Đọc structure HTML – tập trung vào gì?

Khi nhìn HTML, để phục vụ Selenium, ta quan tâm:

- Thuộc tính:
  - `id`
  - `name`
  - `class`
  - `type`, `data-*`, `aria-*`, …
- Cấu trúc:
  - Cha – con (`div` bao quanh `input`, `button`…).
  - Các list (`ul` / `li`, `table` / `tr` / `td`…).
- Text hiển thị:
  - `Đăng nhập`, `Tiếp tục`, … (phục vụ XPath theo text).

Mục tiêu:

- Tìm ra **điểm đặc trưng** để viết selector:
  - Id đẹp: `login-button`, `username-input`,…
  - Class đủ đặc trưng: `btn-login`.
  - Attribute riêng: `data-test="login-button"`.

---

### 3. CSS selector nâng cao

Nhắc lại CSS cơ bản:

- `#id`
- `.class`
- `tag`
- `tag.class1.class2`
- `[attribute='value']`

#### 3.1. Kết hợp selector

HTML:

```html
<form id="login-form">
  <input type="text" name="username" class="input-field">
  <input type="password" name="password" class="input-field">
  <button type="submit" class="btn btn-primary login-btn">Đăng nhập</button>
</form>
```

CSS:

- Input username:

```css
#login-form input[name='username']
```

- Nút login:

```css
#login-form .login-btn
```

Trong Python:

```python
username = driver.find_element(By.CSS_SELECTOR, "#login-form input[name='username']")
login_btn = driver.find_element(By.CSS_SELECTOR, "#login-form .login-btn")
```

---

#### 3.2. Selector theo bắt đầu/kết thúc/contains (attribute)

HTML:

```html
<input id="user_123" />
<input id="user_456" />
<input id="admin_999" />
```

CSS:

- Bắt đầu bằng `user_`:

```css
input[id^='user_']
```

- Kết thúc bằng `_123`:

```css
input[id$='_123']
```

- Chứa `admin`:

```css
input[id*='admin']
```

Trong Selenium:

```python
user_inputs = driver.find_elements(By.CSS_SELECTOR, "input[id^='user_']")
```

---

### 4. XPath nâng cao

Nhắc lại:

- XPath tương đối:
  - `//tag[@attr='value']`
  - `//tag[contains(@attr, 'partial')]`
  - `//tag[text()='Nội dung']`

#### 4.1. contains(), starts-with(), text()

HTML:

```html
<button class="btn btn-primary login-btn">Đăng nhập</button>
```

XPath:

- Chứa class `login-btn`:

```xpath
//button[contains(@class, 'login-btn')]
```

- Button có text chính xác:

```xpath
//button[text()='Đăng nhập']
```

- Chứa text (nếu có thêm khoảng trắng, icon, vv):

```xpath
//button[contains(normalize-space(.), 'Đăng nhập')]
```

---

#### 4.2. Quan hệ cha – con – anh em

HTML:

```html
<div class="field">
  <label>Username</label>
  <input type="text" name="user" />
</div>
```

XPath:

- Input nằm trong field có label “Username”:

```xpath
//div[@class='field' and .//label[text()='Username']]//input
```

Ý nghĩa:

- Tìm `div.field` nào có `label` chữ “Username”.
- Bên trong `div` đó, tìm `input`.

Rất hữu ích khi:

- Không có `id` đẹp.
- Nhưng label lại ổn định.

---

#### 4.3. Index (cẩn thận)

HTML:

```html
<ul id="menu">
  <li><a href="/home">Home</a></li>
  <li><a href="/about">About</a></li>
  <li><a href="/contact">Contact</a></li>
</ul>
```

XPath lấy item thứ 2:

```xpath
//ul[@id='menu']/li[2]/a
```

Nhưng:

- Index dễ gãy nếu:
  - Người ta thêm/bớt item.

Ưu tiên:

- Dùng text nếu ổn định:

```xpath
//ul[@id='menu']//a[text()='About']
```

---

### 5. Tránh selector dễ gãy – nguyên tắc

**Không nên:**

- Dựa vào:
  - Class auto-generated (vd: `css-1x2abc`, `sc-12345`…).
  - XPath tuyệt đối bắt đầu từ `/html/body/...`.
- Dùng index nếu không cần thiết:
  - `//div[3]/span[2]` – rất mỏng manh.

**Nên:**

- Ưu tiên id, name, data-* ổn định.
- Dựa trên:
  - Label / text.
  - Cấu trúc ngữ nghĩa (form, field, menu…).
- Nếu có thể, đề nghị dev thêm `data-test-id`, `data-testid`:
  - Rất chuẩn cho auto test.

---

### 6. Quy trình chọn selector trong thực tế

1. Inspect element bằng DevTools.
2. Xem:
   - `id`:
     - Nếu có id **đẹp, ổn định** → dùng `By.ID`.
   - Nếu không:
     - `name`?
     - `data-*`?
3. Nếu cần structure:
   - Dùng CSS:
     - `#form-id input[name='username']`
   - Hoặc XPath:
     - `//form[@id='form-id']//input[@name='username']`
4. Test selector:
   - Trong DevTools (Ctrl+F):
     - Gõ CSS hoặc XPath.
     - Xem có trúng **đúng 1 element** không.

---

### 7. BÀI TẬP PHẦN 6

1. **Phân tích 1 form login thực tế**:
   - Mở trang login (tài khoản thật hoặc demo).
   - Với mỗi ô:
     - Username.
     - Password.
     - Nút login.
   - Viết:
     - 1 CSS selector.
     - 1 XPath selector.
   - Ghi chú: selector nào bạn thấy “đẹp” hơn.

2. **Dùng label để bắt input**:
   - Tìm form có label rõ ràng (`<label>Username</label>`).
   - Viết XPath dựa trên **text của label**, không dùng id.

3. **Tìm các selector xấu**:
   - Tìm 1 trang dùng class kiểu `sc-12345`, `css-xyz`.
   - Ghi lại 2–3 ví dụ selector xấu.
   - Tự đề xuất selector tốt hơn.

---

### 8. Tổng kết PHẦN 6

Bạn đã:

- Biết inspect DOM đúng cách.
- Đọc HTML để tìm thông tin quan trọng (id, name, class, text, data-*).
- Viết CSS & XPath nâng cao, tránh selector dễ gãy.
- Xây dựng tư duy:
  - “Chọn element **vì sao** như vậy?” – chứ không copy mù từ DevTools.

Các phần sau (alert, iframe, tab, scroll, upload file, …) sẽ tiếp tục yêu cầu kỹ năng chọn selector tốt để automation **vừa ổn định vừa dễ debug**. 

