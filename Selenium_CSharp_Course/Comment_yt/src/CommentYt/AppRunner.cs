// Điều phối toàn bộ flow 1 lần chạy.
// Spec tham chiếu: `YEU_CAU_TOOL_COMMENT_YT.md` mục 3,4,6.
//
// TODO (flow gợi ý):
// - Load comments từ CommentsFileReader
// - Khởi tạo driver từ WebDriverFactory (browser/headless/profile/cookies)
// - Navigate videoUrl
// - Handle popups nếu có (cookie consent, “Got it”, v.v.)
// - Scroll để load comment section (Explicit wait + retry giới hạn)
// - Check stop conditions:
//   - Chưa login => STOP (log + screenshot)
//   - Captcha/verify/restricted => STOP (log + screenshot + page source)
//   - Comments disabled => SKIPPED_DISABLED
// - Loop theo strategy để post:
//   - Focus textbox, type unicode
//   - DryRun: không bấm Post
//   - Non-dryRun: bấm Post + verify đã đăng (ưu tiên tìm thấy text vừa đăng)
//   - Mỗi comment: log status + screenshot
//   - Delay random (min/max)
// - Kết thúc: ghi summary.json + log tổng kết

namespace CommentYt;

internal sealed class AppRunner
{
    public AppRunner()
    {
        // TODO: nhận dependencies qua ctor: config, logger, artifactWriter, ...
    }

    public int Run()
    {
        // TODO: implement
        return 0;
    }
}

