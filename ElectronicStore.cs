using System;
using System.Collections.Generic;

namespace OOP
{
    public class ElectronicsStore
    {
        // List: Laptop ra Smartphone dubai rakhna milchha,
        // kinaki dubai ElectronicDevice hun
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"Added: {device.Brand}");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
                Console.WriteLine($"Removed: {device.Brand}");
            else
                Console.WriteLine("Device not found in store.");
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine($"Total devices: {devices.Count}");
            foreach (ElectronicDevice device in devices)
            {
                // Polymorphism: device anusar aafai sahi ShowInfo() chalchha
                device.ShowInfo();

                // Downcasting: parent lai feri child ma badalne
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }
                Console.WriteLine("----------");
            }
        }
    }
}