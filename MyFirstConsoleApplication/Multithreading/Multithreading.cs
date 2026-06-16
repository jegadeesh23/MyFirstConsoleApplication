using System;
using System.Threading;
using System.Threading.Tasks;

namespace MyFirstConsoleApplication.Multithreading
{
    public class MultithreadingCode
    {
        public MultithreadingCode()
        {
            Console.WriteLine($"From Constructor CurrentThread {Thread.CurrentThread.ManagedThreadId}");

        }


        public async Task DoJob1()
        {
            //Job1();

            Console.WriteLine($"Start of DoJob CurrentThread {Thread.CurrentThread.ManagedThreadId}");

            Console.WriteLine($"Before Call Job1 CurrentThread {Thread.CurrentThread.ManagedThreadId}");

            Task.Run(async () => await Job1());

            Console.WriteLine($"After Call Job1 CurrentThread {Thread.CurrentThread.ManagedThreadId}");

            await Job2();

            Console.WriteLine($"End of DoJob CurrentThread {Thread.CurrentThread.ManagedThreadId}");
        }

        public async Task DoJob2()
        {
            //Job1();

            Console.WriteLine($"Start of DoJob2 CurrentThread {Thread.CurrentThread.ManagedThreadId}");

            var j1 = Task.Run(async () => await Job1());
            var j2 = Task.Run(async () => await Job2());

            //Task.WaitAll(j1,j2);
            await Task.WhenAll(j1, j2);

            Console.WriteLine($"End of DoJob2 CurrentThread {Thread.CurrentThread.ManagedThreadId}");
        }

        public async Task Job1()
        {
            await Task.Delay(5000);
            Console.WriteLine($"Job1 Start CurrentThread {Thread.CurrentThread.ManagedThreadId}");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"item {i} CurrentThread {Thread.CurrentThread.ManagedThreadId}");
            }
            Console.WriteLine($"Job1 End CurrentThread {Thread.CurrentThread.ManagedThreadId}");
        }

        public async Task Job2()
        {
            await Task.Delay(10000);
            Console.WriteLine($"Job2 Start CurrentThread {Thread.CurrentThread.ManagedThreadId}");
            for (int i = 11; i <= 20; i++)
            {
                Console.WriteLine($"item {i} CurrentThread {Thread.CurrentThread.ManagedThreadId}");
            }
            Console.WriteLine($"Job2 End CurrentThread {Thread.CurrentThread.ManagedThreadId}");
        }

        public async Task<string> DownloadFile(string file)
        {
            try
            {
                Console.WriteLine($"DownloadFile Start CurrentThread {Thread.CurrentThread.ManagedThreadId} file {file}");

                Console.WriteLine($"Starting {file}");

                await Task.Delay(3000); // Simulate network call

                if (file.ToLowerInvariant() == "File3".ToLowerInvariant()) throw new Exception("Some thing went wrong");

                Console.WriteLine($"Completed {file}");

                Console.WriteLine($"DownloadFile End CurrentThread {Thread.CurrentThread.ManagedThreadId} file {file}");

                return $"Completed {file}";
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return $"Error {file}";
            }

        }

        public void Calculate(string name)
        {
            Console.WriteLine($"{name} Thread:{Thread.CurrentThread.ManagedThreadId}");

            long sum = 0;

            for (long i = 0; i < 1000; i++)
            {
                sum += i;
            }
        }

        private static object _lock = new object();

        public async Task RaceCondition(bool usingLock)
        {
            int count = 0;

            Task t1 = Task.Run(() =>
            {
                for (int i = 0; i < 10000; i++)
                {
                    Count(ref count, usingLock);
                }
            });

            Task t2 = Task.Run(() =>
            {
                for (int i = 0; i < 10000; i++)
                {
                    Count(ref count, usingLock);
                }
            });

            await Task.WhenAll(t1, t2);

            Console.WriteLine(count);
        }

        private void Count(ref int count, bool usingLock)
        {
            if (usingLock)
            {
                lock (_lock)
                {
                    count++;
                }
            }
            else count++;
        }
    }
}
