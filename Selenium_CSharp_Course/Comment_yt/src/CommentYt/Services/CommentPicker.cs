// Chọn comment theo strategy:
// - sequential: đi lần lượt
// - random: chọn ngẫu nhiên
//
// TODO:
// - Tránh đăng 2 comment giống hệt nhau liên tiếp (spec mục 3.D)
// - Respect maxCommentsPerRun
// - Có thể normalize (trim) để so trùng ổn định

namespace CommentYt.Services;

internal sealed class CommentPicker
{
    // TODO: inject Random + strategy
    public CommentPicker()
    {
    }

    // TODO: trả về IEnumerable<string> theo thứ tự sẽ dùng
}

