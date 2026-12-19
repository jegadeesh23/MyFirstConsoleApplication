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

                if (!char.IsLetterOrDigit(text[l]))
                {
                    l++;
                    continue;
                }
                else if (!char.IsLetterOrDigit(text[r]))
                {
                    r--;
                    continue;
                }

                bool isTrue = text.AsSpan(l, 1).Equals(text.AsSpan(r, 1), StringComparison.OrdinalIgnoreCase);

                if (!isTrue)
                {
                    Console.WriteLine("It is not Palindrome");
                }
                l++;
                r--;
            }

            Console.WriteLine("It is Palindrome");
        }
    }

    
        
}
