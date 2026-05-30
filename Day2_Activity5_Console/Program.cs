using System;

namespace Day2_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double basePrice = 12.50;

            Console.WriteLine("Enter Your age Here:");
            int age=int.Parse(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine("Are You Student? (yes/no)");
            string yn=Console.ReadLine().ToLower();

            double final;

            if (age <= 12 || age >= 65)
            {
                final = basePrice * 0.50;
                Console.WriteLine("50% Discount Applied!");
        
            }
            else if(yn== "yes")
            {   
                final= basePrice * 0.25;
                Console.WriteLine("25% Discount Applied");
                
            }
            else
            {
                final = basePrice;
                Console.WriteLine("No Discount Applied.");
            }
            Console.WriteLine();
            Console.WriteLine("Final Ticket Price: $" + final);
            Console.ReadKey();
        }
    }
}
