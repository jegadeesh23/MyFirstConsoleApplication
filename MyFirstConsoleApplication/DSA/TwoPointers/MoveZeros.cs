using System;

namespace MyFirstConsoleApplication.DSA;
class MoveZeros
{

    int[] arr = [1, 2, 0, 3, 0, 0, 4, 0, 0, 0, 5];

    public MoveZeros()
    {
        Console.WriteLine("UisngPatter");
        UisngPatter();
    }

    public void UisngPatter()
    {
        int l = 0;
        int r = l;

        #region swapping approach
        while(r < arr.Length)
        {
            if (arr[r] != 0)
            {
                int temp = arr[r];
                arr[r] = arr[l]; 
                arr[l] = temp;
                l++;
            }
            r++;
        }
        #endregion


        #region two loops approach
        //while (r < arr.Length)
        //{
        //    if (arr[r] != 0)
        //    {
        //        arr[l] = arr[r];
        //        l++;
        //    }
        //    r++;
        //}

        //for(int i=0; i<arr.Length; i++)
        //{
        //    if(i >= l)
        //    {
        //        arr[i] = 0;
        //    }
        //    Console.Write("{0} ", arr[i]);
        //}
        #endregion

        Console.WriteLine("UisngPatter res {0}", string.Join(" ", arr));
    }
}