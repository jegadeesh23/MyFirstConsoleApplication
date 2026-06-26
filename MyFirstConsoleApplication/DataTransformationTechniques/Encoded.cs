using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstConsoleApplication.DataTransformationTechniques
{
    public static class Encoded
    {
        public static void Invoke()
        {
            string text = "Hello 🌍";

            Console.WriteLine($"text {text}");

            #region UTF 8
            byte[] utf8Bytes = Encoding.UTF8.GetBytes(text);
            Console.WriteLine("UTF-8 Bytes: " + string.Join(" ", utf8Bytes));

            string utf8String = Encoding.UTF8.GetString(utf8Bytes);
            Console.WriteLine("UTF-8 String: " + utf8String);
            #endregion

            #region UTF 16

            byte[] utf16Bytes = Encoding.Unicode.GetBytes(text);
            Console.WriteLine("UTF-16 Bytes: " + string.Join(" ", utf16Bytes));

            string utf16String = Encoding.Unicode.GetString(utf16Bytes);
            Console.WriteLine("UTF-16 String: " + utf16String);
            #endregion

            #region ASCII - American Standard Code for Information Interchange

            byte[] ascii = Encoding.ASCII.GetBytes(text);
            Console.WriteLine("ASCII Bytes: " + string.Join(" ", utf16Bytes));

            string asciiString = Encoding.ASCII.GetString(ascii);
            Console.WriteLine("ASCII String: " + asciiString);

            string base64 = Convert.ToBase64String(ascii);
            #endregion

        }
    }
}
