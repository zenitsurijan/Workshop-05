using System;

namespace workshop05.Task2
{
    public class Vehicle
    {
        // Properties
        public string Brand { get; set; }
        public int Speed { get; set; }   // km/h

        // Methods
        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} is stopping.");
        }

        // Virtual so it can be overridden
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Speed: {Speed} km/h");
        }
    }
}
