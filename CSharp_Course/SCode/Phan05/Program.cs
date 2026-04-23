using System.Text;
using System.Text.Json; // Dùng để chuyển đối tượng sang chuỗi JSON

class Student
{
    public string Id { get; set; }
    public string Name { get; set; }
    public double Score { get; set; }

    public Student(string id, string name, double score)
    {
        Id = id;
        Name = name;
        Score = score;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<Student> list = new List<Student>();
        string path = "students.json";

        while (true)
        {
            Console.WriteLine("\n--- Nhập thông tin sinh viên (Để trống ID để dừng) ---");

            Console.Write("Nhập ID: ");
            string id = Console.ReadLine();
            if (string.IsNullOrEmpty(id)) break; // Thoát nếu ID trống

            Console.Write("Nhập tên: ");
            string name = Console.ReadLine();

            Console.Write("Nhập điểm: ");
            if (!double.TryParse(Console.ReadLine(), out double score))
            {
                Console.WriteLine("Điểm không hợp lệ, mặc định là 0.");
                score = 0;
            }

            // Thêm vào danh sách
            list.Add(new Student(id, name, score));
        }

        // 1. Ghi danh sách vào file dưới định dạng JSON
        try
        {
            // Viết JSON có định dạng đẹp (WriteIndented = true)
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(list, options);
            File.WriteAllText(path, jsonString);

            Console.WriteLine($"\nĐã lưu {list.Count} sinh viên vào file {path}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Lỗi lưu file: " + ex.Message);
        }

        // 2. In danh sách ra màn hình để kiểm tra
        Console.WriteLine("\n--- DANH SÁCH SINH VIÊN ĐÃ NHẬP ---");
        Console.WriteLine($"{"ID",-10} | {"Họ tên",-20} | {"Điểm",-5}");
        Console.WriteLine(new string('-', 40));
        foreach (var s in list)
        {
            Console.WriteLine($"{s.Id,-10} | {s.Name,-20} | {s.Score,-5}");
        }

        Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
        Console.ReadKey();
    }
}