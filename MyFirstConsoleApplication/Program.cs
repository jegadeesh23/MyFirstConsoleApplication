using MyFirstConsoleApplication.DataTransformationTechniques;
using MyFirstConsoleApplication.Deadlock;
using MyFirstConsoleApplication.DelegateAndEvents;
using MyFirstConsoleApplication.Generic;
using MyFirstConsoleApplication.InterviewPracticeQuestions;
using MyFirstConsoleApplication.Linq;
using MyFirstConsoleApplication.MemoryLeak;
using MyFirstConsoleApplication.Multithreading;
using MyFirstConsoleApplication.OOP;
using MyFirstConsoleApplication.SingletonDesignPattern;
using MyFirstConsoleApplication.DSA;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static MyFirstConsoleApplication.Program;

namespace MyFirstConsoleApplication
{
    internal class Program
    {
        readonly static string text;
        public  delegate int Calculate(int a, int b);
        static Program()
        {
            //Console.WriteLine("Test {0}", text);
        }
        static async Task Main(string[] args)
        {

            //object text = "Test world";

            //text.ToString();

            //Console.WriteLine("Hello World");
            //Console.WriteLine(text);
            //Console.Beep();

            ArrayList arrList = new ArrayList { "1", 10 };
            //int[] arr = { 2, 3 };
            int[] arr = new int[] { 2, 3 };
            //int[] arr = new int[10];
            Hashtable hashtbl = new Hashtable() { { 1, "1" }, { 2, "1" } };

            StringBuilder strBui = new StringBuilder();
            strBui.Append("1");
            strBui.Clear();

            dynamic v1 = 1.00;
            int v2 = 1;

            //Console.WriteLine("== {0}", v1 == v2);
            //Console.WriteLine("Equal() {0}", v2.Equals(v1));

            Type t = typeof(Coding);

            //Console.WriteLine("typeof {0}", typeof(Coding));
            //Console.WriteLine(typeof(string));

            // JSON object

            JObject jobject = new JObject(){
                {"name", "Jegadeesh"},
                {"age", "26" }
            };

            jobject["Name"] = "Jegadeesh M";
            jobject["DOB"] = "2000-10-23";

            //Console.WriteLine("JObject  {0}", jobject);

            var SerializeObject = JsonConvert.SerializeObject(jobject);

            //Console.WriteLine("JObject serialize {0}", SerializeObject);
            //Console.WriteLine("JObject serialize {0}", JsonConvert.DeserializeObject(SerializeObject));

            bool IsCallMyGenericClass = false;
            bool IsCallGenericFunction = false;
            bool IscallLinqPratice = false;
            bool IsFactoryMethodDesignPattern = false;
            bool IsSingletonNoThreadSafe = false;
            bool IsSingletonThreadSafe = false;
            bool IsInterviewPracticeQuestionsCoding = false;
            bool IsDeadlock = false;
            bool IsOOP = false;
            bool IsMultithreading = false;
            bool IsDataTransformationTechniques = false;
            bool IsMemoryLeak = false;
            bool IsCodingPracticeQuestions = false;
            bool IsDelegateAndEvents = false;

            // DSA
            bool IsDSATwoPointers = true;


            if (IsCallMyGenericClass)
            {
                //*** Generic function ***
                var isTrue = GenericFunction.AreEqual<int>(10, 10);
                Console.WriteLine(isTrue);

                var isTrue2 = GenericFunction.AreEqual<dynamic>("10", 10);
                Console.WriteLine(isTrue2);

                var isTrue3 = GenericFunction.AreEqual<string>("10", "10");
                Console.WriteLine(isTrue3);
                Console.WriteLine();
            }

            else if (IsCallGenericFunction)
            {
                //*** Generic class ***
                MyGenericClass<int> obj = new MyGenericClass<int>(10);
                int val = obj.GenericMethod(99);
                Console.WriteLine("val {0}", val);
                Console.WriteLine();

                MyGenericClass2<string> gc2 = new MyGenericClass2<string>();
                gc2.message = "Hello";

                gc2.GenericMethod("Jegadeesh", "CBE");
                Console.WriteLine();

                //*** Making the Method as Generic by using the <T1, T2> ***
                MyClass2 c2 = new MyClass2();
                c2.GenericMethod<int, string>(10, "20");
            }

            else if (IscallLinqPratice)
            {
                //*** Linq code practce with normal c# code also ***
                Console.WriteLine("Linq code practce with normal c# code also");
                LinqPratice.Fibonacci();
                Console.WriteLine();

                LinqPratice.SecondHighest();
                Console.WriteLine();

                LinqPratice.FindDuplicates();
                Console.WriteLine();

                LinqPratice.RemoveDuplicates();
                Console.WriteLine();

                LinqPratice.CountFrequency();
                Console.WriteLine();

                LinqPratice.FindFirstNonRepeatingElement();
                Console.WriteLine();

                LinqPratice.ReverseEachWordInSentence();
                Console.WriteLine();

                LinqPratice.CheckPalindrome();
                Console.WriteLine();

                LinqPratice.FindMissingNumber();
                Console.WriteLine();

                LinqPratice.ProductOfIntegerNumbers();
                Console.WriteLine();

                LinqPratice.CountEmployeesPerDepartment();
                Console.WriteLine();

                LinqPratice.GetStudenProgrammingList();
                Console.WriteLine();

                LinqPratice.Union();
                Console.WriteLine();

                LinqPratice.InnerJoin();
                Console.WriteLine();

                LinqPratice.GroupJoin();
                Console.WriteLine();

                LinqPratice.LeftJoin();
                Console.WriteLine();

                LinqPratice.RightJoin();
                Console.WriteLine();

                LinqPratice.FullOuterJoin();
                Console.WriteLine();

                LinqPratice.CrossJoin();
                Console.WriteLine();
            }

            else if (IsFactoryMethodDesignPattern)
            {
                FactoryMethodDesignPattern.Client.SendNotification();
            }

            else if (IsSingletonNoThreadSafe)
            {
                //SingletonDesignPattern.SingletonNoThreadSafe fromTeachaer = SingletonDesignPattern.SingletonNoThreadSafe.GetInstance();
                //fromTeachaer.PrintDetails("From Teacher");

                //SingletonDesignPattern.SingletonNoThreadSafe fromStudent = SingletonDesignPattern.SingletonNoThreadSafe.GetInstance();
                //fromTeachaer.PrintDetails("From Student");

                Parallel.Invoke(
                //Let us Assume PrintTeacherDetails method is Invoked by Thread-1
                () => SingletonDesignPattern.SingletonNoThreadSafe.GetInstance(),
                //Let us Assume PrintStudentDetails method is Invoked by Thread-2
                () => SingletonDesignPattern.SingletonNoThreadSafe.GetInstance()
                );
                Console.ReadLine();
            }

            else if (IsSingletonThreadSafe)
            {

                Parallel.Invoke(
                //Let us Assume PrintTeacherDetails method is Invoked by Thread-1
                () => SingletonThreadSafe.GetInstance(),
                //Let us Assume PrintStudentDetails method is Invoked by Thread-2
                () => SingletonThreadSafe.GetInstance()
                );
                Console.ReadLine();
            }

            else if (IsInterviewPracticeQuestionsCoding)
            {
                Coding.MainMethod();
            }

            else if (IsDeadlock)
            {
                DeadlockPractice.Invoke();
            }

            else if (IsOOP)
            {
                var obj = new class2("Jegadeesh");
                obj.Method2FromClass2();
            }

            else if (IsMultithreading)
            {
                Console.WriteLine($"IsMultithreading Start CurrentThread {Thread.CurrentThread.ManagedThreadId}");
                var obj = new MultithreadingCode();

                //Console.WriteLine($"Before Call DoJob CurrentThread {Thread.CurrentThread.ManagedThreadId}");
                //await obj.DoJob1();
                //await Task.Delay(10000);
                //Console.WriteLine($"After Call DoJob CurrentThread {Thread.CurrentThread.ManagedThreadId}");

                //Console.WriteLine($"Before Call DoJob CurrentThread {Thread.CurrentThread.ManagedThreadId}");
                //await obj.DoJob2();
                //Console.WriteLine($"After Call DoJob CurrentThread {Thread.CurrentThread.ManagedThreadId}");


                // ** concurrency 
                Task<string> t1 = obj.DownloadFile("File1");
                Task<string> t2 = obj.DownloadFile("File2");
                Task<string> t3 = obj.DownloadFile("File3");


                //Task t1 = Task.Run(()=> obj.DownloadFile("File1"));
                //Task t2 = Task.Run(() => obj.DownloadFile("File2"));
                //Task t3 = Task.Run(() => obj.DownloadFile("File3"));

                await Task.WhenAll(t1, t2, t3);

                Console.WriteLine($"t1 {t1.Result}");
                Console.WriteLine($"t2 {t2.Result}");
                Console.WriteLine($"t3 {t3.Result}");

                Console.WriteLine("All downloads completed");
                // ** concurrency

                // ** paralle

                //Parallel.Invoke(
                //    () => obj.Calculate("Task1"),
                //    () => obj.Calculate("Task2"),
                //    () => obj.Calculate("Task3")
                //);

                // ** paralle

                // ** Race Condition

                //await obj.RaceCondition(true);

                // ** Race Condition

                Console.WriteLine($"IsMultithreading End CurrentThread {Thread.CurrentThread.ManagedThreadId}");
            }

            else if (IsDataTransformationTechniques)
            {
                #region encoded technique

                Encoded.Invoke();

                Console.WriteLine();
                #endregion encoded technique - end

                #region hashing

                string password = "Abcde@123_*";

                Console.WriteLine("Using PBKDF2 algorithm");
                var (hash, salt) = Hashing.HashPassword(password);
                Console.WriteLine($"Hash {hash}");
                Console.WriteLine($"Salt {salt}");

                var isMatchPassword = Hashing.VerifyPassword(password, hash, salt);
                Console.WriteLine($"isMatchPassword {isMatchPassword}");

                #endregion
            }

            else if (IsMemoryLeak)
            {
                var obj = new InfiniteLoop();
                obj.CpuLoad();
                obj.MemoryLeak();
            }

            else if (IsCodingPracticeQuestions)
            {
                CodingPracticeQuestions.CheckPrimeNumber();
                Console.WriteLine();

                CodingPracticeQuestions.SortArray();
                Console.WriteLine();

                CodingPracticeQuestions.SwapTwoNumbers();
                Console.WriteLine();

                CodingPracticeQuestions.ReverseString();
                Console.WriteLine();

            }

            else if (IsDelegateAndEvents)
            {

                #region Delegate can point to different methods
                Calculator cal = new Calculator();

                Calculate operation = Calculator.Add;
                Console.WriteLine($"Add {operation.Invoke(10, 25)}");

                operation = cal.Subtract;
                Console.WriteLine($"Subtract {operation(10, 20)}");

                operation = cal.Multiply;
                Console.WriteLine($"Multiply {operation(10, 20)}");

                operation = cal.Divide;
                Console.WriteLine($"Divide {operation(10, 20)}");
                #endregion

                #region One delegate can call multiple methods.
                var orderService = new OrderService();
                var customerNotifier = new CustomerNotifier();
                var driverNotifier = new DriverNotifier();
                var analyticsLogger = new AnalyticsLogger();

                // Subscribing — "please tell me when status changes"
                orderService.StatusChanged += customerNotifier.Notify;
                orderService.StatusChanged += driverNotifier.Notify;
                orderService.StatusChanged += analyticsLogger.Log;
                //orderService.StatusChanged = null;

                // Now simulate the restaurant marking the order ready
                orderService.MarkReadyForPickup(555);
                #endregion

                #region Using Inbuild methods
                UsingInBuildMethods obj = new UsingInBuildMethods();

                Action action = obj.CallActionMethodWithoutParams;
                action();

                Action<string> actionWithParams = obj.CallActionMethodWithParams;
                actionWithParams("Jegadeesh");

                Func<string, string> funcWithSingleParams = obj.CallFuncMethodWithSingleParams;
                Console.WriteLine(funcWithSingleParams("Jegadeesh"));

                Func<string, int, DateTime, string> funcWithMultiParams = obj.CallFuncMethodWithMultiParams;
                Console.WriteLine(funcWithMultiParams("Jegadeesh", 26, DateTime.Now));

                Predicate<string> predicate = obj.CallPredicate;
                Console.WriteLine(predicate("Jegadeesh"));

                #endregion
            }

            else if (IsDSATwoPointers)
            {
                //var twosum = new TwoSum();
                //var validPalindrome = new ValidPalindrome();
                //var removeDuplicatedSortedArray = new RemoveDuplicatedSortedArray();
                var moveZeros = new MoveZeros();
            }

        }
    }
}
