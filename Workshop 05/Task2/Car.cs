using System;

namespace workshop05.Task2
{
    public class Car : Vehicle
    {
        // Unique for Car
        public int Seats { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Seats: {Seats}");
        }
    }
}
