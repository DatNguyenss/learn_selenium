// Page object: thao tác nhập comment + bấm Post + verify.
// TODO:
// - FocusTextbox()
// - TypeComment(string text): đảm bảo unicode không mất ký tự
// - Post(bool dryRun):
//   - nếu dryRun: không bấm post
//   - nếu không: bấm nút Comment
// - VerifyPosted(string text):
//   - ưu tiên tìm thấy text vừa đăng trong thread
//   - fallback: detect UI state (textbox cleared + comment mới render) + điều kiện bổ sung
//
// Yêu cầu kỹ thuật:
// - Dùng Actions ít nhất 1 thao tác (click/keyboard) khi phù hợp
// - Dùng JS executor khi bị click intercept (có giới hạn + log)

namespace CommentYt.Selenium.Pages;

internal sealed class YouTubeCommentComposer
{
    // TODO: ctor nhận IWebDriver + helpers
}

