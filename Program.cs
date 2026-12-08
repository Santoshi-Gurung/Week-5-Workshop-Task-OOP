using System;

namespace OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Task 2: Inheritance =====");

            Car car = new Car("Toyota", 180, 5);
            Motorcycle bike = new Motorcycle("Yamaha", 150, true);

            Console.WriteLine("--- Car ---");
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine("--- Motorcycle ---");
            bike.Start();
            bike.DisplayInfo();
            bike.Stop();

            
            // ===== Task 1 =====
            Console.WriteLine("\n===== Task 1: Encapsulation =====");
            BankAccount account = new BankAccount("ACC-1001", 5000);

            Console.WriteLine($"Account Number: {account.AccountNumber}");

            account.Deposit(2000);
            account.Withdraw(1500);

            // Galat value test garne
            account.Deposit(-100);
            account.Withdraw(100000);

            Console.WriteLine($"Remaining Balance: {account.Balance}");

            
            // ===== Task 3A: Overloading =====
            Console.WriteLine("\n===== Task 3A: Method Overloading =====");
            Printer printer = new Printer();
            printer.Print("Hello");
            printer.Print(100);
            printer.Print("C# is fun", 3);

            // ===== Task 3B: Overriding =====
            Console.WriteLine("\n===== Task 3B: Method Overriding =====");
            NepaliTeacher nepali = new NepaliTeacher();
            nepali.Name = "Ram Sir";
            nepali.Teaching();
            nepali.SalaryInfo();

            EnglishTeacher english = new EnglishTeacher();
            english.Name = "Sita Miss";
            english.Teaching();
            english.SalaryInfo();

            
            // ===== Task 4: Abstraction =====
            Console.WriteLine("\n===== Task 4: Abstraction =====");

            // Abstraction. lekheko le Task 4 ko Car/Bike janauchha
            Abstraction.Car absCar = new Abstraction.Car();
            Abstraction.Bike absBike = new Abstraction.Bike();

            Console.WriteLine("--- Car ---");
            absCar.Display();
            absCar.StartEngine();
            absCar.StopEngine();

            Console.WriteLine("--- Bike ---");
            absBike.Display();
            absBike.StartEngine();
            absBike.StopEngine();

            
            // ===== Task 5: OOP =====
            Console.WriteLine("\n===== Task 5: OOP =====");
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell", 95000);
            Smartphone phone = new Smartphone("Samsung", 45000);
            Smartphone phone2 = new Smartphone("Redmi", 20000);

            store.AddDevice(laptop);
            store.AddDevice(phone);
            store.AddDevice(phone2);

            // RemoveDevice test
            store.RemoveDevice(phone2);

            Console.WriteLine();
            store.ShowAllDeviceDetails();



        }

    }
}