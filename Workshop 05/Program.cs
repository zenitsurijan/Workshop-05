using System;
using System.Reflection;
using System.Threading.Tasks;
using workshop05.Task1;
using workshop05.Task3;
using workshop05.Task5;

namespace workshop05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TASK 1: BankAccount ===");
            RunTask1();

            Console.WriteLine("\n=== TASK 2: Vehicle Inheritance (Car & Motorcycle) ===");
            RunTask2();

            Console.WriteLine("\n=== TASK 3: Printer & Teacher Inheritance ===");
            RunTask3();

            Console.WriteLine("\n=== TASK 4: Abstract Vehicle (Car & Bike) ===");
            RunTask4();

            Console.WriteLine("\n=== TASK 5: ElectronicDevice & ElectronicsStore ===");
            RunTask5();

            Console.WriteLine("\nAll tasks done. Press any key to exit...");
            Console.ReadKey();
        }

        // ---------- TASK 1 Rijan Rai ----------
        static void RunTask1()
        {
            BankAccount myAccount = new BankAccount("ACC12345", 1000);

            Console.WriteLine("Account Number: " + myAccount.AccountNumber);
            Console.WriteLine("Starting Balance: " + myAccount.Balance);

            myAccount.Deposit(500);   // balance -> 1500
            myAccount.Withdraw(300);  // balance -> 1200

            Console.WriteLine("Remaining Balance: " + myAccount.Balance);
        }

        // ---------- TASK 2 Rijan Rai ----------
        static void RunTask2()
        {
            Task2.Car myCar = new Task2.Car
            {
                Brand = "Toyota",
                Speed = 120,
                Seats = 5
            };

            Task2.Motorcycle myBike = new Task2.Motorcycle
            {
                Brand = "Yamaha",
                Speed = 90,
                HasCarrier = true
            };

            Console.WriteLine("Car:");
            myCar.Start();
            myCar.DisplayInfo();
            myCar.Stop();

            Console.WriteLine();

            Console.WriteLine("Motorcycle:");
            myBike.Start();
            myBike.DisplayInfo();
            myBike.Stop();
        }

        // ---------- TASK 3 Rijan Rai ----------
        static void RunTask3()
        {
            // Printer overloads
            Printer printer = new Printer();
            printer.Print("Hello, world!");
            printer.Print(123);
            printer.Print("Hi", 3);

            Console.WriteLine();

            // Teacher hierarchy
            NepaliTeacher nepaliTeacher = new NepaliTeacher { Name = "Rijan" };
            EnglishTeacher englishTeacher = new EnglishTeacher { Name = "Ningwa" };

            Console.WriteLine("NepaliTeacher:");
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();

            Console.WriteLine();

            Console.WriteLine("EnglishTeacher:");
            englishTeacher.Teaching();
            englishTeacher.SalaryInfo();
        }

        // ---------- TASK 4 Rijan Rai ----------
        static void RunTask4()
        {
            Task4.Car car = new Task4.Car();
            Task4.Bike bike = new Task4.Bike();

            Console.WriteLine("Car object:");
            car.Display();
            car.StartEngine();
            car.StopEngine();

            Console.WriteLine();

            Console.WriteLine("Bike object:");
            bike.Display();
            bike.StartEngine();
            bike.StopEngine();
        }

        // ---------- TASK 5 Rijan Rai ----------
        static void RunTask5()
        {
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell", 120000m);
            Smartphone phone = new Smartphone("Samsung", 80000m);

            store.AddDevice(laptop);
            store.AddDevice(phone);

            Console.WriteLine();
            store.ShowAllDeviceDetails();
        }
    }
}
