using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstConsoleApplication.Generic
{
    internal class GenericFunction
    {
        public static bool AreEqual<T>(T val1, T val2)
        {
            try
            {
                return val1.Equals(val2);
            }
            catch (Exception e)
            {
                Console.WriteLine("error {0}", e.StackTrace);
                return false;
            }
        }
    }
}
