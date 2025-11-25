using System;
using workshop05.task5;

namespace workshop05.Task5
{
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, decimal price)
            : base(brand, price)
        {
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop: Battery is now ON.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop - Brand: {Brand}, Price: {Price}");
        }
    }
}
