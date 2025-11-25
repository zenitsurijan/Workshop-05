using System;

namespace workshop05.Task3
{
    public class Printer
    {
        // Print(string message)
        public void Print(string message)
        {
            Console.WriteLine("Printing message: " + message);
        }

        // Print(int number)
        public void Print(int number)
        {
            Console.WriteLine("Printing number: " + number);
        }

        // Print(string message, int count)
        public void Print(string message, int count)
        {
            Console.WriteLine($"Printing message '{message}' {count} times:");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1}: {message}");
            }
        }
    }
}
