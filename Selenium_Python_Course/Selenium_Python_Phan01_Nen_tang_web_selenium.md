## PHẦN 1 – NỀN TẢNG WEB & SELENIUM PYTHON

Mục tiêu:

- Hiểu:
  - Selenium là gì, dùng để làm gì.
  - Trình duyệt hoạt động ra sao ở mức khái niệm.
  - DOM / HTML / CSS / JS liên quan gì tới automation.
  - Selenium khác gì `requests`, Playwright.
  - WebDriver / ChromeDriver làm gì.
- Đây là phần **lý thuyết nền**, chưa code nhiều, nhưng cực kỳ quan trọng để hiểu “vì sao phải làm vậy” ở các phần sau.

---

### 1. Selenium là gì? Dùng để làm gì?

- **Selenium** là bộ thư viện cho phép bạn **điều khiển trình duyệt web bằng code**:
  - Mở trang web.
  - Tìm & click nút.
  - Điền form (username, password, captcha text…).
  - Đọc dữ liệu hiển thị.

Ứng dụng:

- **Web automation**:
  - Tự động đăng nhập, điền form, thao tác lặp đi lặp lại.
- **Test automation**:
  - Viết test kiểm thử giao diện (UI test).
- **Bot tool nội bộ**:
  - Tool riêng để hỗ trợ công việc (ví dụ: tự tải báo cáo từ trang nội bộ).

Selenium hỗ trợ nhiều ngôn ngữ: Python, Java, C#, JS,…  
Trong lộ trình này ta dùng **Python**.

---

### 2. Trình duyệt hoạt động như thế nào? (ở mức cần cho automation)

Khi bạn gõ URL vào Chrome:

1. Trình duyệt gửi request HTTP/HTTPS tới server.
2. Server trả về **HTML + CSS + JS + hình + dữ liệu khác**.
3. Trình duyệt:
   - Phân tích HTML → tạo **DOM tree** (cây phần tử).
   - Áp dụng CSS → vẽ giao diện.
   - Chạy JavaScript:
     - Có thể **thay đổi DOM sau khi trang tải xong** (AJAX, SPA, v.v.).

Quan trọng cho Selenium:

- Selenium **không “nhìn” giao diện như người**, nó **làm việc trực tiếp với DOM**.
- Mọi thao tác (click, gõ chữ, đọc text) đều thông qua DOM.

👉 Khi học Selenium, bạn phải biết:

- Mở DevTools (F12).
- Inspect element.
- Hiểu DOM thay đổi như thế nào khi JS chạy.

---

### 3. DOM là gì? HTML – CSS – JS liên quan ra sao?

- **HTML**: mô tả **cấu trúc** trang:

```html
<button id="login-btn" class="btn primary">Đăng nhập</button>
```

- **DOM** (Document Object Model):
  - Trình duyệt chuyển HTML thành **cây đối tượng**.
  - Mỗi tag HTML → 1 node DOM.

- **CSS**: mô tả **giao diện** (màu, kích thước, layout…).

- **JS (JavaScript)**:
  - Có thể **thay đổi DOM** lúc đang chạy:
    - Thêm/xóa node.
    - Thay đổi text, style.
    - Gửi request AJAX để load thêm dữ liệu.

Selenium:

- Tìm element bằng:
  - `id`, `name`, `class`, `CSS selector`, `XPath` – tất cả đều dựa trên **DOM**.
- Nếu JS **chưa chạy xong**:
  - DOM chưa có element cần tìm → lỗi `NoSuchElementException`.
  - → ta phải dùng **WebDriverWait** để “chờ đúng lúc”.

---

### 4. Selenium vs `requests` vs Playwright

#### 4.1. Selenium vs `requests`

- **`requests`**:
  - Thư viện Python để gửi **HTTP request** mức thấp.
  - Không chạy JavaScript.
  - Không hiển thị giao diện.
  - Phù hợp cho:
    - Gọi API.
    - Web scraping đơn giản khi HTML trả về đã đầy đủ (không JS phức tạp).

- **Selenium**:
  - Điều khiển **trình duyệt thực sự** (Chrome, Firefox, Edge…).
  - JS chạy đầy đủ, giao diện load như người dùng thật.
  - Phù hợp khi:
    - Trang dùng JS nặng, AJAX, SPA.
    - Cần tương tác UI (click, gõ chữ, kéo thả…).

#### 4.2. Selenium vs Playwright

- **Playwright** (và Puppeteer):
  - Thế hệ mới hơn, API modern, thường ổn định / nhanh hơn cho một số use case.
  - Tuy nhiên:
    - Selenium vẫn rất phổ biến trong test automation truyền thống.
    - Nhiều tài liệu & hệ thống cũ dùng Selenium.

Trong giáo trình này:

- Ta học **Selenium Python** vì:
  - Phù hợp mục tiêu học test + automation + scraping cơ bản.
  - Nắm Selenium rồi, chuyển qua Playwright sau này sẽ rất dễ.

---

### 5. WebDriver là gì? ChromeDriver làm gì?

Kiến trúc (đơn giản hóa) khi dùng Selenium:

```text
Code Python
   ↓ (Selenium API)
WebDriver (Python binding)
   ↓ (giao tiếp theo chuẩn WebDriver)
ChromeDriver.exe
   ↓
Chrome Browser
```

Giải thích:

- **WebDriver**:
  - Chuẩn giao tiếp giữa code và trình duyệt.
  - Python chỉ là 1 “client” gọi WebDriver.

- **ChromeDriver**:
  - Chương trình trung gian (một file `.exe`) dành riêng cho Chrome.
  - Nhận lệnh từ WebDriver (qua HTTP/WebSocket).
  - Dùng API nội bộ điều khiển Chrome (mở tab, click element, gõ chữ…).

- **Chrome**:
  - Trình duyệt thực sự mà bạn vẫn dùng hằng ngày.

👉 Khi bạn viết:

```python
from selenium import webdriver

driver = webdriver.Chrome()
driver.get("https://example.com")
```

thì phía dưới:

- `webdriver.Chrome()`:
  - Tìm và chạy `chromedriver`.
  - Mở một phiên Chrome mới.
- `driver.get(...)`:
  - Gửi lệnh “mở URL” tới ChromeDriver → Chrome.

---

### 6. Sai lầm tư duy thường gặp của người mới

- Nghĩ Selenium là:
  - “Thư viện get HTML về rồi parse” (giống `requests`).
  - → Không đúng: Selenium phải **mở trình duyệt** thực.

- Nghĩ “chỉ cần copy XPath từ DevTools là xong”:
  - XPath DevTools thường là **absolute XPath** rất dễ gãy.
  - Sau này ta sẽ học cách viết **selector chuẩn, ổn định**.

- Bỏ qua chuyện **DOM động**:
  - “FindElement rồi click luôn” không chờ gì:
  - → Dẫn tới `NoSuchElementException`, `ElementClickInterceptedException`, `TimeoutException`.
  - → Cần dùng **WebDriverWait** (sẽ đào sâu ở PHẦN 4).

---

### 7. Tóm tắt tư duy sau PHẦN 1

Bạn cần nhớ:

- Selenium = **điều khiển trình duyệt thực bằng code**, không phải chỉ tải HTML.
- Trình duyệt:
  - Nhận HTML → tạo DOM → chạy JS → giao diện cuối.
- Selenium làm việc với **DOM**, không phải ảnh chụp màn hình.
- WebDriver/ChromeDriver:
  - Làm cầu nối giữa code Python và Chrome.
- `requests`:
  - Dùng cho API & scraping đơn giản.
- Selenium:
  - Dùng cho trang có JS phức tạp, cần tương tác UI.

---

### 8. BÀI TẬP PHẦN 1 (không cần code, chủ yếu tư duy)

1. **Tự trả lời (viết ra file `.md` riêng của bạn):**
   - Khi bạn mở `https://facebook.com` trong Chrome, trình duyệt đã làm những bước nào?
   - Theo bạn, tại sao `requests` không phù hợp để tự động login vào Facebook (về mặt kỹ thuật)?

2. **Quan sát DOM:**
   - Mở một trang web bất kỳ (ví dụ: trang login đơn giản).
   - Bấm `F12` → tab Elements:
     - Di chuột vào một ô input / nút login.
     - Ghi lại:
       - `id`, `name`, `class` của element đó.

3. **So sánh Selenium với Playwright / requests:**
   - Viết vài dòng (cảm nhận của bạn) về:
     - Selenium phù hợp cho loại bài toán nào.
     - `requests` phù hợp cho loại bài toán nào.

Sau khi bạn thấy thoải mái với tư duy nền này, ta sẽ sang **PHẦN 2 – CÀI ĐẶT & KHỞI ĐỘNG**, bắt đầu viết dòng code Selenium Python đầu tiên để **mở/đóng Chrome an toàn**. 

