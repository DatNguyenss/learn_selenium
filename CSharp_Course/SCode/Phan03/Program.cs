//class Program

//{
//    class Student
//    {
//        public string Id { get; set; } = "";
//        public string Name { get; set; } = "";
//        public double Score { get; set; }
//    }


//    static void Main(string[] args)
//    {
//        List<Student> students;
//        Console.Write("Nhap n:");
//        int n = int.Parse(Console.ReadLine());
//        students = new List<Student>();
//        for (int i = 0; i < n; i++)
//        {
//            Student st = new Student();
//            string id = Console.ReadLine();
//            st.Id = id;
//            string name = Console.ReadLine();
//            st.Name = name;
//            double score = double.Parse(Console.ReadLine());
//            st.Score = score;

//            students.Add(st);

//        }

//        for (int i = 0; i < students.Count(); i++)
//        {
//            Console.WriteLine($"Sinh vien [{i}] " +
//                $" id : {students[i].Id}" +
//                $" name: {students[i].Name}" +
//                $" score: {students[i].Score}");
//        }

//        //for (int i = 0; i < students.Count(); i++)
//        //{

//        //}

//        var stu = students.Where(x => x.Score > 8);

//        foreach (var item in stu)
//        {
//            Console.WriteLine($"Sinh vien  " +
//                $" id : {item.Id}" +
//                $" name: {item.Name}" +
//                $" score: {item.Score}");
//        }

//        Console.ReadLine();
//    }
//}

class Program
{
    static int FindMax(int[] arr)
    {
        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max) max = arr[i];
        }
        return max;
    }

    static int FindMin(int[] arr)
    {
        int min = arr.Min();
        return min;
    }

    static void Main(string[] args)
    {
        //int[] numbers = { 1, 5, 9, 2, 8 };
        //int maxVal = FindMax(numbers);
        //Console.WriteLine($"Gia tri lon nhat la: {maxVal}");
        //int minVal = FindMin(numbers);
        //Console.WriteLine($"Gia tri nho nhat la: {minVal}");


        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());

        List<int> numbers = new List<int>();

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhap phan tu thu {i + 1}: ");
            int val = int.Parse(Console.ReadLine());
            numbers.Add(val);
        }

        // In ra để kiểm tra
        Console.WriteLine("Cac so vua nhap: " + string.Join(", ", numbers));
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (numbers[j] > numbers[i])
                {
                    int tmp = numbers[j];
                    numbers[j] = numbers[i];
                    numbers[i] = tmp;
                }
            }
        }


        Console.ReadLine();
    }
}


