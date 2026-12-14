using System;
using System.Linq;
using System.Text;

namespace MyFirstConsoleApplication.DSA
{
    public class ValidPalindrome
    {
        //readonly string text = "madam";
        //readonly string text = "car";
        readonly string text = "";

        public ValidPalindrome()
        {
            Console.WriteLine("UsingBruteForce");
            UsingBruteForce();

            Console.WriteLine("UsingLinq");
            UsingLinq();

            Console.WriteLine("UsingTwoPointer");
            UsingTwoPointer();
        }
        public void UsingBruteForce()
        {
            var revText = new StringBuilder();

            for (int i = text.Length - 1; i >= 0; i--)
            {
                revText.Append(text[i]);
            }

            if (text.ToString() == revText.ToString())
            {
                Console.WriteLine("It is Palindrome");
            }
            else
            {
                Console.WriteLine("It is Not Palindrome");
            }
        }

        public void UsingLinq()
        {
            var revText = string.Join("", text.Reverse());
  

            if (text.ToString() == revText.ToString())
            {
                Console.WriteLine("It is Palindrome");
            }
            else
            {
                Console.WriteLine("It is Not Palindrome");
            }
        }

        public void UsingTwoPointer()
        {
            int l = 0;
            int r = text.Length - 1;

            while (l < r)
            {
                if (text[l] != text[r])
                {
                    Console.WriteLine("It is Not Palindrome");
                    return;
                }

                l++;
                r--;
            }

            Console.WriteLine("It is Palindrome");
        }
    }

    
        
}
