using System;

namespace workshop05.task5
{
    public abstract class ElectronicDevice
    {
        // Private fields
        private string brand;
        private decimal price;

        // Encapsulated properties
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price cannot be negative. Value ignored.");
                }
                else
                {
                    price = value;
                }
            }
        }

        // Constructor
        protected ElectronicDevice(string brand, decimal price)
        {
            Brand = brand;
            Price = price;
        }

        // Abstract method
        public abstract void ShowInfo();
    }
}
