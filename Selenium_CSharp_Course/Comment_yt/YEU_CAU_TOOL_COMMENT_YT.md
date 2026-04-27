# Yêu cầu khách hàng: Tool Selenium tự động comment YouTube

## 1) Mục tiêu
Tôi là **khách hàng**. Tôi muốn bạn xây dựng một tool bằng **Selenium WebDriver (C#)** để **tự động đăng comment** lên **một video YouTube cụ thể** theo danh sách nội dung có sẵn.

Tool phải có khả năng chạy ổn định trên trang load động, có log + bằng chứng (screenshot) cho từng lần thao tác, và có cơ chế dừng an toàn khi gặp các tình huống bị chặn.

> Lưu ý: Tool dùng cho mục đích học tập/kiểm thử luồng UI. Bạn cần thiết kế để **tránh spam** và có chế độ **Dry-run**.

---

## 2) Input / Config bắt buộc
Tool đọc cấu hình từ file (ví dụ: `appsettings.json` hoặc `config.json`).

- **videoUrl**: URL video YouTube cần comment.
- **browser**: `chrome` | `edge` (tối thiểu hỗ trợ 1).
- **headless**: `true/false`.
- **profileMode** (chọn 1 cách triển khai và ghi rõ trong README):
  - **chromeUserDataDir** + **profileDirectory** (dùng profile đã login sẵn), hoặc
  - **cookieFilePath** (load cookies để vào trạng thái đăng nhập).
- **commentsSourcePath**: đường dẫn file comment (ví dụ `comments.txt` mỗi dòng 1 comment).
- **postStrategy**: `sequential` | `random`.
- **maxCommentsPerRun**: số comment tối đa mỗi lần chạy.
- **delaySecondsMin/Max**: delay ngẫu nhiên giữa các comment (để mô phỏng người dùng).
- **timeouts**:
  - `pageLoadSeconds`
  - `explicitWaitSeconds`
- **stopConditions**:
  - dừng nếu gặp **captcha/verify**,
  - dừng nếu **không đăng nhập**,
  - dừng nếu YouTube báo **restricted / blocked**.
- **dryRun**: `true/false` (dry-run không bấm nút Post).
- **outputDir**: thư mục output log/screenshot.

---

## 3) Luồng nghiệp vụ bắt buộc (Functional Requirements)

### A. Khởi động và điều hướng
- Mở trình duyệt theo config (kèm profile/cookies nếu có).
- Truy cập `videoUrl`.
- Nếu xuất hiện popup (cookie consent / “Sign in” prompt / “Got it” / các dialog giới thiệu), tool phải:
  - cố gắng **đóng** nếu có thể và an toàn,
  - nếu không đóng được thì log rõ ràng và tiếp tục/hoặc dừng theo stopConditions.

### B. Tải khu vực comment (lazy load)
- Tool phải scroll để YouTube load comment section.
- Không dùng `Thread.Sleep` để “chờ đại”; phải dùng **Explicit Wait** + điều kiện hợp lý.
- Có retry có giới hạn (ví dụ 3 lần) nếu comment section chưa xuất hiện.

### C. Kiểm tra điều kiện trước khi đăng comment
Tool phải phát hiện và xử lý các tình huống sau (ít nhất log + screenshot):
- **Chưa đăng nhập** (ví dụ thấy nút Sign in hoặc không có avatar tài khoản): **dừng** và báo lỗi rõ.
- **Comments disabled**: ghi nhận status `SKIPPED_DISABLED`.
- **Bị chặn/captcha/verify**: **dừng ngay**, lưu screenshot + page source.
- **Không thể nhập comment** (textbox không interactable / bị che): retry click/scroll/wait; nếu vẫn fail thì ghi `FAILED_UI_BLOCKED`.

### D. Đăng comment theo danh sách
Với mỗi comment được chọn từ file:
- Click vào ô “Add a comment…” để focus.
- Nhập nội dung comment:
  - hỗ trợ unicode/tiếng Việt,
  - không bị mất ký tự,
  - không đăng 2 comment **giống hệt nhau liên tiếp** (tự loại trùng).
- Nếu `dryRun=true`:
  - chỉ nhập xong và chụp screenshot, **không bấm** Post.
- Nếu `dryRun=false`:
  - bấm nút **Comment** để đăng.
  - verify thành công bằng 1 trong các cách (chọn 1 và làm ổn định):
    - tìm thấy comment text vừa đăng trong thread (ưu tiên), hoặc
    - detect UI state thay đổi (textbox cleared + comment mới render) kèm điều kiện bổ sung.
- Sau mỗi comment:
  - chụp screenshot,
  - ghi log status `SUCCESS/FAILED/SKIPPED`,
  - delay ngẫu nhiên trong khoảng cấu hình.

---

## 4) Yêu cầu kỹ thuật Selenium (bắt buộc dùng)
Trong project phải thể hiện các kỹ thuật sau (dùng thật, không “demo”):
- **Explicit Wait** (WebDriverWait + điều kiện phù hợp).
- **Actions** (ít nhất 1 thao tác: click/keyboard/hover khi cần).
- **JavaScriptExecutor**:
  - scroll tới element,
  - hoặc click fallback khi bị intercept (có giới hạn, có log).
- **Exception handling**:
  - xử lý `StaleElementReferenceException`,
  - `ElementClickInterceptedException`,
  - `TimeoutException`,
  - có retry có giới hạn (ví dụ 2 lần).
- **Screenshot + PageSource khi fail**.

---

## 5) Non-functional Requirements (chất lượng)
- **Ổn định**: chạy 3 lần liên tiếp không crash; nếu fail phải có log + bằng chứng rõ.
- **Chống flaky**:
  - ưu tiên locator bền,
  - không hardcode sleep để “fix”.
- **Quan sát được**:
  - log theo từng bước,
  - summary cuối run.
- **An toàn**:
  - giới hạn số comment mỗi lần chạy,
  - stop ngay khi gặp captcha/verify.

---

## 6) Output & Báo cáo
Trong `outputDir` phải có:
- **run.log**: log chi tiết theo timestamp.
- **screenshots/**: ảnh theo từng bước (đặt tên có index + timestamp).
- **summary.json** (hoặc `summary.txt`): tổng kết:
  - `attempted`, `success`, `failed`, `skipped`,
  - danh sách reason fail/top errors,
  - runtime.

---

## 7) Deliverables (bàn giao)
Bạn bàn giao các mục sau trong folder `Comment_yt`:
- Source code tool.
- File cấu hình mẫu (`appsettings.json`).
- File comment mẫu (`comments.txt`).
- `README.md`:
  - cách chạy,
  - cách cấu hình profile/cookies,
  - cách bật dry-run,
  - nơi xem log/report/output.

---

## 8) Tiêu chí nghiệm thu
Tôi sẽ nghiệm thu theo checklist:
- Tool mở đúng `videoUrl`, load được comment section bằng scroll/wait.
- Tự phát hiện được **chưa login / disabled / captcha** và xử lý đúng theo spec.
- Đăng được comment (hoặc dry-run đúng) theo danh sách.
- Có screenshot + log + summary đầy đủ.
- Không có `Thread.Sleep` để chờ element (chỉ cho delay “giống người” giữa các comment).

