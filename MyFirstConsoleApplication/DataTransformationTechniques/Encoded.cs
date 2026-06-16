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

            byte[] utf8Bytes = Encoding.UTF8.GetBytes(text);
            Console.WriteLine("UTF-8 Bytes: " + string.Join(" ", utf8Bytes));

            byte[] utf16Bytes = Encoding.Unicode.GetBytes(text);
            Console.WriteLine("UTF-16 Bytes: " + string.Join(" ", utf16Bytes));

            byte[] ascii = Encoding.ASCII.GetBytes(text);
            Console.WriteLine("ASCII Bytes: " + string.Join(" ", utf16Bytes));

            string base64 = Convert.ToBase64String(ascii);

            string decodedText = Encoding.UTF8.GetString(utf8Bytes);
            Console.WriteLine("Decoded String: " + decodedText);
        }
    }
}
