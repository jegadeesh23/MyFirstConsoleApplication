using System;

namespace MyFirstConsoleApplication.Generic
{
    internal class MyGenericClass<T>
    {
        private T GenericMemberVal;

        public MyGenericClass(T val)
        {
            GenericMemberVal = val;
        }

        public T GenericMethod(T GenericParamsVal)
        {
            //Console.WriteLine("GenericMethod val {0}", val);
            //Console.WriteLine("GenericMethod val {0}", val);

            Console.WriteLine($"Parameter type: {typeof(T).ToString()}, Value: {GenericParamsVal}");
            Console.WriteLine($"Return type: {typeof(T).ToString()}, Value: {GenericMemberVal}");
            return GenericMemberVal;
        }

        public T GenericProperty { get; set; }

    }

    internal class MyGenericClass2<T>
    {
        public T message;
        public MyGenericClass2()
        {

        }

        public void GenericMethod(T Name, T Location)
        {
            Console.WriteLine($"Message: {message}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Location: {Location}");
        }
    }

    //*** Making the Method as Generic by using the <T1, T2> ***
    internal class MyClass2
    {
        public void GenericMethod<T1, T28>(T1 val1, T28 val2)
        {
            Console.WriteLine($"Parameter T1 type: {typeof(T1)}: Parameter T2 type: {typeof(T28)}");
            Console.WriteLine($"Parameter 1: {val1} : Parameter 2: {val2}");
        }
    }

}
