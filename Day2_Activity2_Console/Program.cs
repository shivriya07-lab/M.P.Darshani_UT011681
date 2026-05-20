namespace Day2_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Your Score Here:");
            double score=double.Parse(Console.ReadLine());
            Console.WriteLine();
            if(score<0 || score>100)
            {
                Console.WriteLine("INVALID SCORE! Please enter Valid score..");
            }
            else if (score >= 90 && score <= 100)
            {
                Console.WriteLine("Grade: A");
            }
            else if (score >= 80 && score <= 89)
            {
                Console.WriteLine("Grade: B");
            }
            else if (score >= 70 && score <= 79)
            {
                Console.WriteLine("Grade: C");
            }
            else if (score >= 60 && score <= 69)
            {
                Console.WriteLine("Grade: D");
            }
            else
            {
                Console.WriteLine("Grade:F");
            }
            Console.ReadKey();
        }
    }
}
