using System;

namespace workshop05.Task3
{
    public class Teacher
    {
        public string Name { get; set; }

        // Virtual so child can override
        public virtual void Teaching()
        {
            Console.WriteLine($"{Name}: Teacher teaches in English");
        }

        // Cannot be overridden
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: Salary is provided monthly.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine($"{Name}: Teacher teaches in Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
        // No override, uses base Teaching()
    }
}
