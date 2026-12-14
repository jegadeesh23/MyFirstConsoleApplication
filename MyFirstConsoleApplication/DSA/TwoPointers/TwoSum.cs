using System;
using System.Collections.Generic;

namespace MyFirstConsoleApplication.DSA
{
    public class TwoSum
    {
        //readonly int[] arr = { 1, 2, 3, 4, 5 };
        //readonly int target = 8;

        readonly int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15 };
        readonly int target = 20;

        public TwoSum()
        {
            // call the function and get target value index


            var BruteForceRes = UsingBruteForce();
            Console.WriteLine(string.Join(" ", BruteForceRes));

            var UsingDictRes = UsingDict();
            Console.WriteLine(string.Join(" ", UsingDictRes));

            var UsingPatter = UsingPattern();
            Console.WriteLine(string.Join(" ", UsingPatter));
        }
        public int[] UsingBruteForce()
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] + arr[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            return new int[] { };
        }
        public int[] UsingDict()
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();

            for (int i = 0; i < arr.Length; i++)
            {
                int val = target - arr[i];

                if (dict.ContainsKey(val))
                {
                    return new int[] { dict[val], i };
                }
                else
                {
                    dict.Add(arr[i], i);
                }
            }

            return new int[] { };
        }
        public int[] UsingPattern()
        {
            int l = 0;
            int r = arr.Length - 1;

            while (l < r)
            {
                if (arr[l] + arr[r] == target)
                {
                    return new int[] { l, r };
                }
                else if (arr[l] + arr[r] < target)
                {
                    l++;
                }
                else
                {
                    r--;
                }
            }

            return new int[] { };
        }

    }
}
