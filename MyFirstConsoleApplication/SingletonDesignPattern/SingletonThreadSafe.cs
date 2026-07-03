using System;
using System.Reflection;

namespace MyFirstConsoleApplication.SingletonDesignPattern
{
    //https://dotnettutorials.net/lesson/thread-safe-singleton-design-pattern/
    public sealed class SingletonThreadSafe
    {

        //This variable value will be increment by 1 each time the object of the class is created
        private static int Counter = 0;
        //This variable is going to store the Singleton Instance
        private static SingletonThreadSafe Instance = null;
        //The following Static Method is going to return the Singleton Instance

        //To use the lock, we need to create one variable
        private static readonly object _lock = new object();

        public static SingletonThreadSafe GetInstance()
        {
            Console.WriteLine("Calling GetInstance Function");
            //This is thread-safe
            //As long as one thread locks the resource, no other thread can access the resource
            //As long as one thread enters into the Critical Section, 
            //no other threads are allowed to enter the critical section
            lock (_lock)
            { //Critical Section Start
                if (Instance == null)
                {
                    Instance = new SingletonThreadSafe();
                }
            } //Critical Section End
            //Once the thread releases the lock, the other thread allows entering into the critical section
            //But only one thread is allowed to enter the critical section
            //Return the Singleton Instance
            return Instance;

        }

        //Constructor is Private means, from outside the class we cannot create an instance of this class
        private SingletonThreadSafe()
        {
            //Each Time the Constructor called, increment the Counter value by 1
            Counter++;
            Console.WriteLine("Counter Value " + Counter.ToString());
        }
        //The following can be accesed from outside of the class by using the Singleton Instance
        public void PrintDetails(string message)
        {
            Console.WriteLine(message);
        }
    }

    public sealed class SingletonThreadSafeWithInBuildLazyLoading
    {
        private static int Counter = 0;
        private SingletonThreadSafeWithInBuildLazyLoading()
        {
            Counter++;
            Console.WriteLine("Counter Value " + Counter.ToString());
        }

        private static Lazy<SingletonThreadSafeWithInBuildLazyLoading>
            Instance = new Lazy<SingletonThreadSafeWithInBuildLazyLoading>(() => new SingletonThreadSafeWithInBuildLazyLoading());

        public static SingletonThreadSafeWithInBuildLazyLoading GetInstance()
        {
            Console.WriteLine("Calling GetInstance Function");
            return Instance.Value;
        }

        public void PrintDetails(string message)
        {
            Console.WriteLine(message);
        }
    }
}
