using System;
using System.Collections.Generic;

namespace C_D21
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 38, 27, 43, 3, 9, 82, 10 };
            Console.WriteLine("Before Sort:" + string.Join(", ", nums));

            int[] sorted = Mergesort(nums);
            Console.WriteLine("After Sort:" + string.Join(", ", sorted));
        }
        static int[] Mergesort(int[] arr)

        {
            if (arr.Length <= 1)
                return arr;

            int mid = arr.Length / 2;


            int[] left = new int[mid];
            int[] right = new int[arr.Length - mid];

            Array.Copy(arr, 0, left, 0, mid);
            Array.Copy(arr, mid, right, 0, arr.Length - mid);

            left = Mergesort(left);
            right = Mergesort(right);

            return Merge(left, right);
        }


        static int[] Merge(int[] left, int[] right)
        {
            List<int> result = new List<int>();
            int i = 0, j = 0;

            while (i < left.Length && j < right.Length)
            {
                if (left[i] <= right[j])
                {
                    result.Add(left[i]);
                    i++;
                }
                else
                {
                    result.Add(right[j]);
                    j++;
                }
            }


            while (i < left.Length)
            {
                result.Add(left[i]);
                i++;
            }

            while (j < right.Length)
            {
                result.Add(right[j]);
                j++;
            }

            return result.ToArray();
        }
    }    
}
