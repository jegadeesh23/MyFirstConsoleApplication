using System;
using System.Collections.Generic;
using System.Linq;



namespace MyFirstConsoleApplication.InterviewPracticeQuestions
{
    public class Employee
    {
        public int id;
        public string name;
        public DateTime DOJ;
    }

    internal static class Coding
    {
        static Coding()
        {

        }

        public static void MainMethod()
        {
            //  Get the user which are join in the 2025  
            List<Employee> emp = new List<Employee>(){
            new Employee() {id = 1, name = "Raja", DOJ = DateTime.Parse("12/1/25".ToString())},
            new Employee() {id = 1, name = "Jegadeesh", DOJ = DateTime.Parse("12/1/24".ToString())}
            };

            List<Employee> fil = emp.Where(e => e.DOJ.Year == 2025).ToList();

            Console.WriteLine("Length {0}", fil.Count());

            foreach (Employee item in fil)
            {
                Console.WriteLine("emp name {0}", item.name);
            }
            //  Get the user which are join in the 2025 


            //  Product of numbers 
            int[] nums = new int[] { 1, 2, 3, 4, 4 };

            int count = nums.Aggregate((n1, n2) => n1 * n2);

            Console.WriteLine("Count {0}", count);
            //  Product of numbers 

            //  Remove duplicate nums 
            int[] dupnums = new int[] { 1, 2, 3, 4, 4 };
            Console.WriteLine("unique values {0}", string.Join(", ", dupnums.Distinct()));
            //  Remove duplicate nums 

            // Find the frequency of char
            string name = "Mohana Jegadeesh";

            var linqFre = name.Replace(" ",string.Empty).GroupBy(e => e).Select(g => new { chara = g.Key, Count = g.Count() });

            foreach (var item in linqFre)
            {
                Console.WriteLine("Linq frequency {0} - {1}", item.chara, item.Count);
            }

            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (char ch in name.Replace(" ", string.Empty))
            {
                if (dict.ContainsKey(ch))
                {
                    dict[ch] = dict[ch]++;
                }
                else
                {
                    dict[ch] = 1;
                }
            }
            Console.WriteLine();
            Console.WriteLine("frequency {0}", string.Join(" ", dict.ToList()));
            // Find the frequency of char
        }

    }
}
