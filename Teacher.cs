using System;

namespace OOP
{
    public class Teacher
    {
        public string Name { get; set; } = "";
        
        public virtual void Teaching()
        {
            Console.WriteLine($"{Name}: Teacher teaches in English");
        }

        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}: Salary is paid on the 1st of every month");
        }
    }
}