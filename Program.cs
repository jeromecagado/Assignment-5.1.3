namespace Assignment_5._1._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numArray = { 1, 2, 3, 1 };

            Console.WriteLine($"[{string.Join(",", numArray)}] has {(IsDistinct(numArray)? "duplicates" : "no duplicates")}");
        }

        static bool IsDistinct(int[] myArray)
        {
            HashSet<int> numSet = new();

            foreach(int num in myArray)
            {
                if (numSet.Contains(num)) {
                    return true;
                }
                numSet.Add(num);
            }
            return false;
        }
    }
}
