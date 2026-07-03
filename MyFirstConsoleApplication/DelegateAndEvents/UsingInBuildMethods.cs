using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstConsoleApplication.DelegateAndEvents
{
    public class UsingInBuildMethods
    {
        public void CallActionMethodWithoutParams()
        {
            Console.WriteLine("Call Action Method Without Params");
        }

        public void CallActionMethodWithParams(string str)
        {
            Console.WriteLine($"Call Action Method Without Params = {str}");
        }

        public string CallFuncMethodWithSingleParams(string str)
        {
            return $"Func Method with single params = {str}";
        }

        public string CallFuncMethodWithMultiParams(string str, int num, DateTime date)
        {
            return $"Func Method with multi params = {str}, {num}, {date}";
        }

        public bool CallPredicate(string str)
        {
            return str == "Jegadeesh";
        }
    }
}
