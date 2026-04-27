// Ghi artifacts vào outputDir:
// - screenshots theo từng step
// - page source khi fail/blocked/captcha
//
// TODO:
// - Đặt tên file có: index + timestamp + stepName
// - Tạo folder `screenshots/` nếu chưa có
// - API gợi ý:
//   - SaveScreenshot(driver, stepName, index?)
//   - SavePageSource(driver, stepName, index?)

namespace CommentYt.Infrastructure.Artifacts;

internal sealed class ArtifactWriter
{
    // TODO: nhận outputDir + logger
}

