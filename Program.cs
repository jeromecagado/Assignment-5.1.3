using System;

namespace Assignment_5._1._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numArray = { 1, 2, 3, 1 };

            Console.WriteLine($"[{string.Join(",", numArray)}] has {(IsDistinct(numArray) ? "duplicates" : "no duplicates")}");
        }

        static bool IsDistinct(int[] myArray)
        {
            //HashSet<int> numSet = new();

            //foreach(int num in myArray)
            //{
            //    if (numSet.Contains(num)) {
            //        return true;
            //    }
            //    numSet.Add(num);
            //}
            //return false;

            // O(1) Space way
            int bitMap = 0;

            foreach (int num in myArray)
            {
                if (num < 0 || num >= 32)
                {
                    throw new ArgumentOutOfRangeException($"{num} is out of range of a 32 bit vector map.");
                }

                int bitMask = 1 << num;
                if ((bitMask & bitMap) != 0)
                {
                    return true;
                }
                bitMap |= bitMask;
            }
            return false;
        }
    }
}
