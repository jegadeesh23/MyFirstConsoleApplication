using System;
using System.Threading;

namespace MyFirstConsoleApplication.Deadlock
{
    public class BankAccount
    {
        public int Id { get; set; }
        public decimal Balance { get; set; }
        public readonly object Lock = new object();
    }

    public static class DeadlockPractice
    {
        static BankAccount accountA = new BankAccount { Id = 1, Balance = 1000 };
        static BankAccount accountB = new BankAccount { Id = 2, Balance = 500 };

        static void Transfer(BankAccount from, BankAccount to, decimal amount)
        {
            lock (from.Lock)                        // Thread 1 locks A, Thread 2 locks B
            {
                Thread.Sleep(100);                  // Simulates some work (makes deadlock easier to trigger)
                lock (to.Lock)                      // Thread 1 waits for B, Thread 2 waits for A 💀
                {
                    from.Balance -= amount;
                    to.Balance += amount;
                    Console.WriteLine($"Transferred {amount} from {from.Id} to {to.Id}");
                }
            }
        }

        public static void Invoke()
        {
            // Thread 1: A → B  (locks A first, then tries B)
            var t1 = new Thread(() => Transfer(accountA, accountB, 100));

            // Thread 2: B → A  (locks B first, then tries A)
            var t2 = new Thread(() => Transfer(accountB, accountA, 50));

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join(); // ← Program hangs here forever
        }

    }





}
