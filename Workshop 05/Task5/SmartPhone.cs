using System;
using workshop05.task5;

namespace workshop05.Task5
{
    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, decimal price)
            : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone: Camera is enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone - Brand: {Brand}, Price: {Price}");
        }
    }
}
