using System;

namespace OOP
{
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }

        // Laptop ko matra method
        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery is now ON.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop -> Brand: {Brand}, Price: Rs. {Price}");
        }
    }
}