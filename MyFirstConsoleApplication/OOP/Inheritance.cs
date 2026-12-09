using System;

namespace MyFirstConsoleApplication.OOP
{
    public class class1
    {
        public class1()
        {
            Console.WriteLine("Parameter Less Constructor From Class 1");
        }

        public class1(string name)
        {
            Console.WriteLine($"Single Parameter Constructor From Class 1 {name}");
        }

        public void Method1FromClass1()
        {
            Console.WriteLine("Method 1 From Class 1");
        }

        private void Method1FromClass2()
        {
            Console.WriteLine("Method 2 From Class 1");
        }
    }

    public class class2 : class1
    {
        public class2()
        {
            Console.WriteLine("Parameter Less Constructor From Class 2");
        }

        public class2(string name) : base(name)
        {
            Console.WriteLine("Single Parameter Constructor From Class 2 {0}", name);
        }

        public void Method2FromClass2()
        {
            Console.WriteLine("Method 2 From Class 2");
            base.Method1FromClass1();
        }
    }
}
