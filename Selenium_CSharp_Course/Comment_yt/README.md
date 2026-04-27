# Comment_yt (Selenium C#) — Skeleton

Mục tiêu: tool Selenium tự động comment YouTube theo yêu cầu trong `YEU_CAU_TOOL_COMMENT_YT.md`.

## Bạn cần làm gì tiếp

- Điền cấu hình trong `appsettings.json`
- Điền danh sách comment trong `input/comments.txt`
- Cài nuget Selenium + logging (gợi ý bên dưới)
- Code theo các TODO trong thư mục `src/CommentYt/`

## Cấu trúc thư mục

- `src/CommentYt/`
  - `Program.cs`: entrypoint
  - `AppRunner.cs`: điều phối luồng chạy 1 lần
  - `Models/`: model config + result
  - `Services/`: chọn comment, delay, stop condition
  - `Infrastructure/`: log, artifacts (screenshot/page source), summary writer, đọc file
  - `Selenium/`: khởi tạo driver + helpers
  - `Selenium/Pages/`: Page Object cho YouTube
  - `Selenium/Guards/`: check login/captcha/restricted
  - `Selenium/Locators/`: tập trung selector
- `input/`: dữ liệu đầu vào
- `output/`: nơi sinh log/screenshot/summary

## Gợi ý package (bạn tự cài)

- Selenium:
  - `Selenium.WebDriver`
  - `Selenium.Support`
  - `WebDriverManager` (tuỳ chọn) hoặc tự quản lý driver
- Config:
  - `Microsoft.Extensions.Configuration`
  - `Microsoft.Extensions.Configuration.Json`
- Logging (tuỳ chọn):
  - `Serilog` + `Serilog.Sinks.File`

