using System;
using System.Collections.Generic;
using workshop05.task5;

namespace workshop05.Task5
{
    public class ElectronicsStore
    {
        private readonly List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"{device.Brand} added to store.");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"{device.Brand} removed from store.");
            }
            else
            {
                Console.WriteLine($"{device.Brand} not found in store.");
            }
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("=== All Devices in Store ===");

            foreach (var device in devices)
            {
                // Polymorphic call
                device.ShowInfo();

                // Downcast and call child-specific methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }

                Console.WriteLine();
            }
        }
    }
}
