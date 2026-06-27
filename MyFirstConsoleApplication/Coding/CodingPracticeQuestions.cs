using System;
using System.Linq;

namespace MyFirstConsoleApplication
{
    public static class CodingPracticeQuestions
    {
        #region CheckPrimeNumber
        public static void CheckPrimeNumber()
        {
            int num;

            Console.WriteLine("Enter the valid number to check prime or nor");
            if (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("Not valid number");
                return;
            }

            if (num < 2)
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
        #endregion

        #region Sort an Array
        public static void SortArray()
        {
            //without using built-in sort functions
            int[] arr = { 1, 10, 26, 19, 101, 100, 0, -1, 89, 2 };

            // Array.Sort(arr); // In build function

            for (int i = 0; i < arr.Length; i++)
            {

                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        int temp = arr[i];

                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }

            Console.WriteLine($"Sort the array without using in build function {string.Join(" ", arr)}");

            // using Linq 
            int[] arr2 = { 1, 10, 26, 19, 101, 100, 0, -1, 89, 2 };
            arr2 = arr2.OrderBy(x => x).ToArray();

            Console.WriteLine($"Sort the array using linq {string.Join(" ", arr2)}");
        }
        #endregion

        #region Swap two numbers
        public static void SwapTwoNumbers()
        {
            //without using a third variable.
            int a = 10;
            int b = 20;

            a = a + b; // 30
            b = a - b; // 30 - 20 = 10
            a = a - b; // 30 - 10 = 20

            Console.WriteLine($"Swap two numbers without using a third variable a is {a} b is {b}");

            // using tuple swap
            int c = 30;
            int d = 40;

            (a, d) = (d, c);
            Console.WriteLine($"Tuple swap c is {c} d is {d}");
        }
        #endregion

        #region Reverse a String 
        public static void ReverseString()
        {
            Console.WriteLine("Enter the string to reverse");

            string str = Console.ReadLine();

            if (string.IsNullOrEmpty(str))
            {
                Console.WriteLine("Invalid string");
                return;
            }

            string revStr = string.Empty;

            // without using built-in methods.
            for (int i = str.Length - 1; i >= 0; i--)
            {
                revStr = revStr + str[i];
            }

            Console.WriteLine($"Reverse string {revStr}");


            // using linq
            string revStrLinq = new string(str.Reverse().ToArray());

            Console.WriteLine($"Reverse string using linq {revStrLinq}");

            if (str == revStrLinq) Console.WriteLine("The given string is Palindrome");
            else Console.WriteLine("The given string is not Palindrome");

            bool isPalindome = str.SequenceEqual(str.Reverse());
            if (isPalindome) Console.WriteLine("The given string is Palindrome using linq");
            else Console.WriteLine("The given string is not Palindrome using linq");
        }
        #endregion
    }
}
