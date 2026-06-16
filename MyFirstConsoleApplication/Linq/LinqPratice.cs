using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace MyFirstConsoleApplication.Linq
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DeptId { get; set; }
        public decimal Salary { get; set; }
    }

    public class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
    }

    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<string> Programming { get; set; }
    }

    public class LinqPratice
    {
        static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "John", DeptId = 1, Salary = 50000 },
            new Employee { Id = 2, Name = "Alice", DeptId = 2, Salary = 60000 },
            new Employee { Id = 3, Name = "Bob", DeptId = 1, Salary = 55000 },
            new Employee { Id = 4, Name = "David", DeptId = 3, Salary = 45000 },
            new Employee { Id = 5, Name = "Emma", DeptId = 2, Salary = 70000 },
            new Employee { Id = 6, Name = "Chris", DeptId = 4, Salary = 40000 } // no matching dept (for left join practice)
        };

        static List<Department> departments = new List<Department>
        {
            new Department { Id = 1, DeptName = "HR" },
            new Department { Id = 2, DeptName = "IT" },
            new Department { Id = 3, DeptName = "Finance" },
            new Department { Id = 5, DeptName = "R&D" }
            // DeptId 4 missing intentionally
        };

        static List<Student> students = new List<Student>()
         {
                new Student() { ID = 1, Name = "James", Email = "James@j.com", Programming = new List<string>() { "C#", "Jave", "C++" } },
                new Student() { ID = 2, Name = "Sam", Email = "Sara@j.com", Programming = new List<string>() { "WCF", "SQL Server", "C#" }},
                new Student() { ID = 3, Name = "Patrik", Email = "Patrik@j.com", Programming = new List<string>() { "MVC", "Jave", "LINQ" } },
                new Student() { ID = 4, Name = "Sara", Email = "Sara@j.com", Programming = new List<string>() { "ADO.NET", "C#", "LINQ" } }
        };

        public static void Fibonacci()
        {
            int count = 0;
            //int nNum = int.Parse(Console.ReadLine());


            int first = 0;
            int second = 1;

            Console.WriteLine("Fibonacci");

            while (count < 10)
            {
                Console.Write(first + " ");

                int next = first + second;
                
                first = second;
                second = next;

                count++;
            }
        }

        public static void SecondHighest()
        {
            //*** Second highest number ***
            //int[] num = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] num = new int[3] { 7, 10, 8 };

            int val = num.OrderByDescending(x => x).Skip(1).First();
            Console.WriteLine("Second highest value from linq {0}", val);

            //normal code level
            int firHighVal = 0;
            int senHighVal = 0;
            foreach (int item in num)
            {
                if (item > firHighVal)
                {
                    senHighVal = firHighVal;
                    firHighVal = item;
                }
                else if (item > senHighVal && item != firHighVal)
                {
                    senHighVal = item;
                }
            }
            Console.WriteLine("Second highest value {0}", senHighVal);
        }

        public static void FindDuplicates()
        {
            int[] nums = { 1, 2, 3, 2, 4, 1, 1 };
            var dupnums = nums.GroupBy(x => x).Where(g => g.Count() >= 2).Select(g => g.Key).ToList();

            Console.WriteLine("Duplicate nums from linq: {0}", string.Join(", ", dupnums));

            //normal code level
            ArrayList dulval = new ArrayList();
            for (int i = 0; i < nums.Length; i++)
            {

                for (int j = i; j < nums.Length; j++)
                {
                    if (nums[i] == nums[j] && i != j)
                    {
                        if (!dulval.Contains(nums[i]))
                        {
                            dulval.Add(nums[i]);
                        }

                        break;
                    }
                }
            }

            Console.WriteLine("Duplicate nums {0}", string.Join(", ", dulval.ToArray()));
        }

        public static void RemoveDuplicates()
        {
            int[] nums = { 1, 2, 3, 2, 4, 1, 1 };

            var uniqueNums = nums.Distinct().ToList();
            Console.WriteLine("RemoveDuplicates from linq {0}", string.Join(", ", uniqueNums));

            //normal code level
            ArrayList uniqueNums2 = new ArrayList();
            foreach (int item in nums)
            {
                if (!uniqueNums2.Contains(item))
                {
                    uniqueNums2.Add(item);
                }
            }

            //two pointer function
            //for(int i=0; i<nums.Length; i++)
            //{
            //    int count = 1;
            //    for(int j=0; j<nums.Length; j++)
            //    {
            //        if (nums[i] == nums[j] && i != j)
            //        {
            //            count++;
            //            break;
            //        }
            //    }

            //    if (count == 1) 
            //    {
            //        uniqueNums2.Add(nums[i]);
            //    }
            //}

            Console.WriteLine("RemoveDuplicates {0}", string.Join(", ", uniqueNums2.ToArray()));
        }

        public static void CountFrequency()
        {
            //Count frequency of each element
            int[] nums = { 1, 2, 3, 2, 4, 1, 1 };

            var numFrequ = nums.GroupBy(x => x).Select(g => new { num = g.Key, counts = g.Count() });
            Console.WriteLine("CountFrequency from linq {0}", string.Join(", ", numFrequ));
            Console.WriteLine("CountFrequency from linq {0}", string.Join(", ",
                numFrequ.Select(x => $"{x.num} -> {x.counts}")
            ));

            //normal code level
            Dictionary<int, int> dic = new Dictionary<int, int>();

            foreach (int item in nums)
            {
                if (dic.ContainsKey(item))
                {
                    dic[item]++;
                }
                else dic[item] = 1;
            }

            Console.WriteLine("CountFrequency {0}", string.Join(", ", dic.ToArray()));
        }

        public static void FindFirstNonRepeatingElement()
        {
            string str = "sddsdw";

            char nonReapetele = str.GroupBy(n => n).Where(g => g.Count() == 1).Select(g => g.Key).FirstOrDefault();

            Console.WriteLine("FindFirstNonRepeatingElement from linq {0}", nonReapetele);

            //normal code level
            for (int i = 0; i < str.Length; i++)
            {
                var count = 0;
                for (int j = 0; j < str.Length; j++)
                {
                    if (str[i] == str[j] && i != j)
                    {
                        count++;
                    }
                }

                if (count == 0)
                {
                    Console.WriteLine("FindFirstNonRepeatingElement {0} ", str[i]);
                    break;
                }
            }
        }

        public static void ReverseEachWordInSentence()
        {
            string str = "hello world";
            str = str.Replace(" ", "");

            var reverseStr = str.Reverse();
            Console.WriteLine("ReverseEachWordInSentence from linq {0}", string.Join("", reverseStr));

            //normal code level
            string reverseStr2 = String.Empty;
            for (int i = str.Length - 1; i >= 0; i--)
            {
                reverseStr2 = reverseStr2 + str[i];
            }

            Console.WriteLine("ReverseEachWordInSentence {0}", reverseStr2);
        }

        public static void CheckPalindrome()
        {
            /*
             The LINQ SequenceEqual Method in C# checks whether two sequences are equal. 
            If two sequences are equal, it returns true; otherwise, it returns false. 
            Two sequences are considered to be equal when both the sequences have the same number of elements, 
            as well as the same values, and should be present in the same order. 
            There are two overloaded versions available for this SequenceEqual Method in LINQ. They are as follows.
             */

            string str = "madam";

            bool isTrue = str.SequenceEqual(str.Reverse());
            Console.WriteLine("CheckPalindrome from linq {0}", isTrue);

            // test check for SequenceEqual not for Palindrome
            //List<string> cityList1 = new List<string> { "Delhi", "Hyderabad", "Mumbai" };
            //List<string> cityList2 = new List<string> { "Delhi", "Mumbai", "Hyderabad" };
            //bool IsEqualMS = cityList1.SequenceEqual(cityList2);

            //Console.WriteLine("SequenceEqual from linq {0}", IsEqualMS);

            //string[] list1 = { "apple", "banana" };
            //string[] list2 = { "APPLE", "Banana" };

            //// This returns false (default case-sensitive)
            //bool result1 = list1.SequenceEqual(list2);

            //// This returns true (explicitly case-insensitive)
            //bool result2 = list1.SequenceEqual(list2, StringComparer.OrdinalIgnoreCase);

            //normal code level
            string reverseStr = string.Empty;
            for (int i = str.Length - 1; i >= 0; i--)
            {
                reverseStr += str[i];
            }

            if (str.ToLowerInvariant() == reverseStr.ToLowerInvariant()) Console.WriteLine("CheckPalindrome {0}", true);
            else Console.WriteLine("CheckPalindrome {0}", false);
        }

        public static void FindMissingNumber()
        {
            int[] nums = { 1, 2, 3, 5 };
            int start = nums.Min();
            int count = nums.Max() - start + 1;

            IEnumerable<int> missingNums = Enumerable.Range(start, count).Except(nums);

            Console.WriteLine("FindMissingNumber from linq{0} ", string.Join(" ", missingNums));

            //normal code level
            int n = nums.Max();
            // Gauss’s Summation Formula (Mathematics)
            int expectedSum = n * (n + 1) / 2;

            int actualSum = 0;

            foreach (int num in nums)
            {
                actualSum += num;
            }

            Console.WriteLine("FindMissingNumber {0}", expectedSum - actualSum);
        }

        public static void ProductOfIntegerNumbers()
        {
            int[] nums = { 1, 2, 3, 4, 5 };

            int tol = nums.Aggregate((n1, n2) => n1 * n2);
            //int tol = nums.Aggregate(10,(n1, n2) => n1 * n2); with intial values
            Console.WriteLine("ProductOfIntegerNumbers from linq {0}", tol);
        }

        public static void CountEmployeesPerDepartment()
        {
            IEnumerable<dynamic> empl = employees.GroupBy(g => g.DeptId).Select(g => new
            {
                dept = g.Key,
                count = g.Count()
            });

            foreach (var item in empl)
            {
                Console.WriteLine($"CountEmployeesPerDepartment from linq {item.dept} {item.count}");
            }


            var empName = employees
                    .GroupJoin(departments,
                        emp => emp.DeptId,
                        dep => dep.Id,
                        (emp, depGroup) => new { emp, depGroup })
                    .SelectMany(
                        x => x.depGroup.DefaultIfEmpty(),
                        (x, dep) => new
                        {
                            DeptId = x.emp.DeptId,
                            DeptName = dep?.DeptName ?? "Department Not Found"
                        })
                    .GroupBy(x => new { x.DeptId, x.DeptName })
                    .Select(g => new
                    {
                        g.Key.DeptId,
                        g.Key.DeptName,
                        Count = g.Count()
                    });

            foreach (var item in empName)
            {
                Console.WriteLine($"CountEmployeesPerDepartment with Name from linq {item.DeptName} {item.DeptId} {item.Count}");
            }
        }

        public static void GetStudenProgrammingList()
        {
            var promList = students.SelectMany(s => s.Programming).Distinct();

            //Console.WriteLine("GetStudenProgrammingList from linq \n{0} ", string.Join(" \n", promList));

            foreach (var item in promList)
            {
                Console.WriteLine("GetStudenProgrammingList from linq {0}", item);
            }
        }

        public static void Union()
        {
            List<int> ds1 = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
            List<int> ds2 = new List<int>() { 1, 3, 5, 8, 9, 10 };

            var uniqueVal = ds1.Union(ds2);

            Console.WriteLine("Union from linq {0}", string.Join(" ", uniqueVal));
        }

        public static void InnerJoin()
        {
            var data = from emp in employees
                       join dept in departments on emp.DeptId equals dept.Id
                       select new { EmpName = emp.Name, DeptName = dept.DeptName };

            foreach (var item in data)
            {
                Console.WriteLine($"InnerJoin linq query syntax join {item.EmpName} - {item.DeptName}");
            }
            Console.WriteLine();

            var data2 = employees.Join(departments, emp => emp.DeptId, dept => dept.Id, (emp, dept) => new { EmpName = emp.Name, DeptName = dept.DeptName });

            foreach (var item in data)
            {
                Console.WriteLine($"InnerJoin linq method syntax join {item.EmpName} - {item.DeptName}");
            }
        }

        public static void GroupJoin()
        {
            /*
            The GroupJoin method is similar to Join, but it groups elements from the first sequence 
            and associates them with matching elements from the second sequence.
            */

            var data = from dept in departments
                       join emp in employees on dept.Id equals emp.DeptId into grouped
                       select new { dept = dept, GroupItems = grouped };

            foreach (var item in data)
            {
                Console.WriteLine($"GroupJoin elements 1 linq query syntax join {item.dept.DeptName}");

                foreach (var item2 in item.GroupItems)
                {
                    Console.WriteLine($"GroupJoin elements 2 linq query syntax join {item2.Name}");
                }
                Console.WriteLine();
            }

            var data2 = departments.GroupJoin(employees, dept => dept.Id, emp => emp.DeptId, (dept, grouped) => new { dept, GroupItems = grouped });

            foreach (var item in data2)
            {
                Console.WriteLine($"GroupJoin elements 1 linq method syntax join {item.dept.DeptName}");

                foreach (var item2 in item.GroupItems)
                {
                    Console.WriteLine($"GroupJoin elements 2 linq method syntax join {item2.Name}");
                }
                Console.WriteLine();
            }
        }

        public static void LeftJoin()
        {
            var data = from emp in employees
                       join dept in departments on emp.DeptId equals dept.Id into grouped
                       from depts in grouped.DefaultIfEmpty()
                       select new { emp, depts };

            foreach (var item in data)
            {
                Console.WriteLine("LeftJoin linq queery syntax {0} - {1}", item.emp.Name, item.depts?.DeptName);
            }
            Console.WriteLine();

            var data2 = employees.GroupJoin(departments, emp => emp.DeptId, dept => dept.Id, (emp, dept) => new { emp, dept })
                .SelectMany(x => x.dept.DefaultIfEmpty(), (x, y) => new { employee = x.emp, dept = y });

            foreach (var item in data2)
            {
                Console.WriteLine("LeftJoin linq method syntax {0} - {1}", item.employee.Name, item.dept?.DeptName);
            }
        }

        public static void RightJoin()
        {
            var data = from dept in departments
                       join emp in employees on dept.Id equals emp.DeptId into grouped
                       from emps in grouped.DefaultIfEmpty()
                       select new { dept, emps };

            foreach (var item in data)
            {
                Console.WriteLine("RightJoin linq queery syntax {0} - {1}", item.emps?.Name, item.dept?.DeptName);
            }
            Console.WriteLine();

            var data2 = departments.GroupJoin(employees, dept => dept.Id, emp => emp.DeptId, (dept, emp) => new { dept, emp })
                .SelectMany(x => x.emp.DefaultIfEmpty(), (x, y) => new { dept = x.dept, emp = y });

            foreach (var item in data2)
            {
                Console.WriteLine("RightJoin linq method syntax {0} - {1}", item.emp?.Name, item.dept?.DeptName);
            }
        }

        public static void FullOuterJoin()
        {
            // left join

            var left = employees.GroupJoin(departments, emp => emp.DeptId, dept => dept.Id, (emp, dept) => new { emp, dept })
                .SelectMany(x => x.dept.DefaultIfEmpty(), (x, y) => new { employee = x.emp, dept = y });

            // right join 

            var right = departments.GroupJoin(employees, dept => dept.Id, emp => emp.DeptId, (dept, emp) => new { dept, emp })
                .SelectMany(x => x.emp.DefaultIfEmpty(), (x, y) => new { employee = y, dept = x.dept });

            var finalData = left.Union(right).Distinct();

            foreach (var item in finalData)
            {
                Console.WriteLine("FullOuterJoin linq method syntax {0} - {1}", item.employee?.Name, item.dept?.DeptName);
            }

        }

        public static void CrossJoin()
        {
            //CROSS JOIN produces a Cartesian product of two tables
            var data = from emp in employees
                       from dept in departments
                       select new { emp, dept };

            foreach (var item in data)
            {
                Console.WriteLine("CrossJoin linq query syntax {0} - {1}", item.emp.Name, item.dept.DeptName);
            }
            Console.WriteLine();

            var data2 = employees.SelectMany(emp => departments, (emp, dept) => new { emp, dept });


            foreach (var item in data2)
            {
                Console.WriteLine("CrossJoin linq method syntax {0} - {1}", item.emp.Name, item.dept.DeptName);
            }
        }
    }
}
