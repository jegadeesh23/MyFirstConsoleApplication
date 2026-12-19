using System;
using System.Linq;
using System.Collections;

namespace MyFirstConsoleApplication.DSA;

class RemoveDuplicatedSortedArray
{
    //readonly int[] arr = [ 1, 1, 1, 2, 3, 4, 4, 5, 6, 6 ];
    //readonly int[] arr = [1, 1, 2];
    //readonly int[] arr = [1, 2, 3, 4];
    readonly int[] arr = [1,2,3,3,4,4];


    //readonly int[] arr = [1, 2, 2, 3, 4]; //[1,2,3,4]
    //readonly int[] arr = [1, 2, 2, 2, 3]; //[1,2,3]
    //readonly int[] arr = [1, 1, 1, 1]; //[1]
    //readonly int[] arr = [1, 2, 3, 4]; //[1, 2, 3, 4]
    //readonly int[] arr = [1, 2, 3, 3, 3]; //[1,2,3]
    //readonly int[] arr = [1, 2, 2, 2, 3, 3, 4]; //[1,2,3,4]


    public RemoveDuplicatedSortedArray()
    {
        Console.WriteLine("Remove Duplicated from Sorted Array");

        //Console.WriteLine("UsingBruteForce");
        //UsingBruteForce();

        Console.WriteLine("UsingPattern");
        UsingPattern();
    }

    public void UsingBruteForce()
    {
        ArrayList uniqueArr = new ArrayList();

        foreach (int num in arr)
        {
            if (!uniqueArr.Contains(num))
            {
                uniqueArr.Add(num);
            }
        }

        Console.WriteLine("Unique Values {0}", string.Join(" ", uniqueArr.ToArray()));
    }

    public void UsingPattern()
    {
        int l = 0;
        int r = l+1;

        while (r < arr.Length)
        {
            if (arr[l] == arr[r])
            {
                r++;
            }
            else
            {
                l++;
                arr[l] = arr[r];
                r++;
            }
        }

        for(int i=0; i<=l; i++)
        {
            Console.Write("{0} ", arr[i]);
        }
    }
}
