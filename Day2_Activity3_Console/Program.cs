namespace Day2_Activity3_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hey buddy,Enter Your Weight in Kg Here:");
            double weight= double.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine("Hey buddy,Enter Your height in m Here:");
            double height = double.Parse(Console.ReadLine());
            double BMI = weight / (height * height);
            Console.WriteLine($"Your BMI is {BMI:F2}");
            Console.WriteLine();
            if (BMI >= 30)
            {
                Console.WriteLine("Sorry Dear,You Are Obesity :(,Take Care Of YourSelf ");
            }
            else if (BMI >= 25 && BMI <= 29.9)
            {
                Console.WriteLine("Dear You Are Overweight!! Take Care Of YourSelf");
            }
            else if (BMI <= 24.9 && BMI >= 18.5)
            {
                Console.WriteLine("Hey You are Normalweight :), Take Care Of YourSelf");
            }
            else
            {
                Console.WriteLine("Dear,You are UnderWeight!! Take care Of YourSelf..");
            
            }
            Console.ReadKey();
        }
    }
}
