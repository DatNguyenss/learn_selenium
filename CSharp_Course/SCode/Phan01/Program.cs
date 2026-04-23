// Viết chương trình:- Nhập 2 số `a`, `b` từ bàn phím.
// - Nhập 1 toán tử: `+`, `-`, `*`, `/`.
// - In ra kết quả `a (op) b`.


Console.WriteLine("Nhap so a:");

if (!int.TryParse(Console.ReadLine(), out int a))
{
    Console.WriteLine("Nhap so khong hop le!");
    return;
}

Console.WriteLine("Nhap so b:");
if (!int.TryParse(Console.ReadLine(), out int b))
{
    Console.WriteLine("Nhap so khong hop le!");
    return;
}


Console.WriteLine("Nhap toan tu:");
string op = Console.ReadLine() ?? "";

switch (op)
{
    case "+":
        Console.WriteLine($"{a}+{b}={a + b}");
        break;
    case "-":
        Console.WriteLine($"{a}-{b}={a - b}");
        break;
    default:
        Console.WriteLine("loi");
        break;
}

