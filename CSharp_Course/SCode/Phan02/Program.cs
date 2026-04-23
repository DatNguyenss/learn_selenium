//class Program
//{
//    static int Sum(int[] arr)
//    {
//        int sum = 0;
//        for (int i = 0; i < arr.Length; i++)
//            sum += arr[i];

//        return sum;
//    }

//    static int Max(int[] arr)
//    {
//        int a = arr[0];
//        for (int i = 1; i < arr.Length; i++)
//        {
//            if (a < arr[i])
//                a = arr[i];
//        }
//        return a;
//    }

//    static int Min(int[] arr)
//    {
//        int a = arr[0];
//        for (int i = 1; i < arr.Length; i++)
//        {
//            if (a > arr[i])
//                a = arr[i];
//        }
//        return a;
//    }

//    static void Main(string[] args)
//    {
//        int[] c = { 1, 3, 2, 6, 4, 8, 5 };

//        Console.WriteLine("Sum = " + Sum(c));
//        Console.WriteLine("Max = " + Max(c));
//        Console.WriteLine("Min = " + Min(c));

//        Console.ReadLine();
//    }
//}

class Program
{
    static int[] NhapMangDiem()
    {
        Console.WriteLine("nhap do dai: ");
        int n = int.Parse(Console.ReadLine());

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        return arr;

    }
    static void InMang(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine($"a[{i}]= {arr[i]}");
        }
    }
    static double TinhTrungBinh(int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
        }
        return sum / arr.Length;
    }
    static int DemSoDau(int[] arr, int diemDau = 5)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] >= diemDau)
            {
                sum++;
            }
        }
        return sum;
    }
    static void TinhTongVaTrungBinh(int[] arr, out int tong, out double trungBinh)
    {
        tong = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            tong += arr[i];
        }
        trungBinh = tong / arr.Length;
    }


    static void Main(string[] args)
    {
        int[] arr = NhapMangDiem();
        InMang(arr);
        //Console.WriteLine("Diem trung binh: " + TinhTrungBinh(arr));
        //Console.WriteLine("So mon dau: " + DemSoDau(arr));

        int tong;
        double trungBinh;
        TinhTongVaTrungBinh(arr, out tong, out trungBinh);
        Console.WriteLine($"tong: {tong}, trung binh: {trungBinh}");
        Console.ReadKey();
    }
}