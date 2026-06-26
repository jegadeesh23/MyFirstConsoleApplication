using System;

namespace MyFirstConsoleApplication.CodingPracticeQuestions
{
    public static class CodingPracticeQuestions
    {
        public static void CheckPrimeNumber()
        {
            int num;

            Console.WriteLine("Enter the valid number");
            if (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("Not valid number");
                return;
            }

            if(num < 2)
            {
                Console.WriteLine("Given number is not prime number");
            }

            
            Console.WriteLine("Math.Sqrt {0}", Math.Sqrt(num));

            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                Console.WriteLine("num {0}", i);
                if (num % i == 0)
                {
                    Console.WriteLine("Given number is not prime number");
                    return;
                }
            }

            Console.WriteLine("Is prime number");

        }
    }
}
