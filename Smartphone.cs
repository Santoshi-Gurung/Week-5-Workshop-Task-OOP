using System;

namespace OOP
{
    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }

        // Smartphone ko matra method
        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera is enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone -> Brand: {Brand}, Price: Rs. {Price}");
        }
    }
}