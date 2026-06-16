using System;
using System.Collections.Generic;

namespace MyFirstConsoleApplication.MemoryLeak
{
    public class InfiniteLoop
    {
        public void CpuLoad()
        {
            while (true)
            {
                Console.WriteLine("CPU Load....");
            }
        }

        private static List<string> data = new List<string>();

        public void MemoryLeak()
        {
            while (true)
            {
                data.Add(new string('A', 10000));
            }
        }
    }
}
