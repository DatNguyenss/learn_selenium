//namespace EmployeeManagement
//{
//    class Employee
//    {
//        public string Id { get; set; }
//        public string Name { get; set; }
//        public double Salary { get; set; }

//        public Employee(string id, string name, double salary)
//        {
//            Id = id;
//            Name = name;
//            Salary = salary;
//        }

//        public void PrintInfo()
//        {
//            Console.WriteLine($"ID: {Id} | Name: {Name} | Salary: {Salary}");
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            List<Employee> list = new List<Employee>();
//            int choice;

//            while (true)
//            {
//                Console.WriteLine("\n===== MENU =====");
//                Console.WriteLine("1. Thêm nhân viên");
//                Console.WriteLine("2. Sửa nhân viên");
//                Console.WriteLine("3. Xoá nhân viên");
//                Console.WriteLine("4. In danh sách");
//                Console.WriteLine("5. Lương cao nhất");
//                Console.WriteLine("0. Thoát");

//                Console.Write("Chọn: ");
//                choice = int.Parse(Console.ReadLine());

//                switch (choice)
//                {
//                    case 1:
//                        Console.Write("ID: ");
//                        string id = Console.ReadLine();

//                        Console.Write("Name: ");
//                        string name = Console.ReadLine();

//                        Console.Write("Salary: ");
//                        double salary = double.Parse(Console.ReadLine());

//                        list.Add(new Employee(id, name, salary));
//                        break;

//                    case 2:
//                        Console.Write("Nhập ID cần sửa: ");
//                        string updateId = Console.ReadLine();

//                        var empUpdate = list.FirstOrDefault(e => e.Id == updateId);
//                        if (empUpdate != null)
//                        {
//                            Console.Write("Tên mới: ");
//                            empUpdate.Name = Console.ReadLine();

//                            Console.Write("Lương mới: ");
//                            empUpdate.Salary = double.Parse(Console.ReadLine());
//                        }
//                        else
//                        {
//                            Console.WriteLine("Không tìm thấy nhân viên.");
//                        }
//                        break;

//                    case 3:
//                        Console.Write("Nhập ID cần xoá: ");
//                        string deleteId = Console.ReadLine();

//                        var empDelete = list.FirstOrDefault(e => e.Id == deleteId);
//                        if (empDelete != null)
//                        {
//                            list.Remove(empDelete);
//                            Console.WriteLine("Đã xoá.");
//                        }
//                        else
//                        {
//                            Console.WriteLine("Không tìm thấy.");
//                        }
//                        break;

//                    case 4:
//                        foreach (var emp in list)
//                        {
//                            emp.PrintInfo();
//                        }
//                        break;

//                    case 5:
//                        if (list.Count > 0)
//                        {
//                            var maxSalary = list.OrderByDescending(e => e.Salary).First();
//                            Console.WriteLine("Nhân viên lương cao nhất:");
//                            maxSalary.PrintInfo();
//                        }
//                        else
//                        {
//                            Console.WriteLine("Danh sách rỗng.");
//                        }
//                        break;

//                    case 0:
//                        return;

//                    default:
//                        Console.WriteLine("Lựa chọn không hợp lệ.");
//                        break;
//                }
//            }
//        }
//    }
//}

namespace BankSystem
{
    // ================= ABSTRACT CLASS =================
    abstract class Account
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Số tiền nạp không hợp lệ.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Nạp {amount} thành công.");
        }

        public abstract bool Withdraw(decimal amount);

        public void PrintBalance()
        {
            Console.WriteLine($"Tài khoản {AccountNumber} - Số dư: {Balance}");
        }
    }

    // ================= SAVING ACCOUNT =================
    class SavingAccount : Account
    {
        private const decimal MinimumBalance = 500;

        public SavingAccount(string accountNumber, decimal initialBalance)
            : base(accountNumber, initialBalance)
        {
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Số tiền rút không hợp lệ.");
                return false;
            }

            if (Balance - amount < MinimumBalance)
            {
                Console.WriteLine("Không thể rút. Phải giữ tối thiểu 500.");
                return false;
            }

            Balance -= amount;
            Console.WriteLine($"Rút {amount} thành công (Saving).");
            return true;
        }
    }

    // ================= CHECKING ACCOUNT =================
    class CheckingAccount : Account
    {
        private const decimal OverdraftLimit = -1000;

        public CheckingAccount(string accountNumber, decimal initialBalance)
            : base(accountNumber, initialBalance)
        {
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Số tiền rút không hợp lệ.");
                return false;
            }

            if (Balance - amount < OverdraftLimit)
            {
                Console.WriteLine("Vượt quá hạn mức âm cho phép.");
                return false;
            }

            Balance -= amount;
            Console.WriteLine($"Rút {amount} thành công (Checking).");
            return true;
        }
    }

    // ================= PROGRAM =================
    class Program
    {
        static void Main(string[] args)
        {
            List<Account> accounts = new List<Account>();

            accounts.Add(new SavingAccount("S001", 2000));
            accounts.Add(new CheckingAccount("C001", 1000));

            foreach (var acc in accounts)
            {
                acc.PrintBalance();
                acc.Deposit(500);
                acc.Withdraw(1500);
                acc.PrintBalance();
                Console.WriteLine("----------------------");
            }
        }
    }
}