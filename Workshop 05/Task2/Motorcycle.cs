using System;

namespace workshop05.Task2
{
    public class Motorcycle : Vehicle
    {
        // Unique for Motorcycle
        public bool HasCarrier { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Has Carrier: {HasCarrier}");
        }
    }
}
