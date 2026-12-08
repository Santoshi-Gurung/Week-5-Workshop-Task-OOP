using System;

namespace OOP
{
    public class NepaliTeacher : Teacher
    {
    
        public override void Teaching()
        {
            Console.WriteLine($"{Name}: Teacher teaches in Nepali");
        }
    }
}