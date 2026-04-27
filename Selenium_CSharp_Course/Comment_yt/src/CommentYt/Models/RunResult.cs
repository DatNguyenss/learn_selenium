// Kết quả 1 lần chạy để ghi `summary.json`/`summary.txt`.
// TODO:
// - Thêm fields: attempted/success/failed/skipped + danh sách item chi tiết
// - Lưu runtime start/end, top errors/reasons
// - Dùng làm output cho SummaryWriter

namespace CommentYt.Models;

internal sealed class RunResult
{
    public int Attempted { get; set; }
    public int Success { get; set; }
    public int Failed { get; set; }
    public int Skipped { get; set; }

    // TODO: List<CommentAttemptResult> Attempts { get; set; } = new();
    // TODO: string? StopReason { get; set; }
}

