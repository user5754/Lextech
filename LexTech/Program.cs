using LexTech.Services;

/*
 * Given an array containing numbers taken from the range 0 to n, find the one number that is missing from the array
 */

namespace LexTech;
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers separated by commas (e.g., 3,0,1):");
            // Example input
            var input = Console.ReadLine() ?? string.Empty;
            var nums = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            var finder = new SumMissingNumberFinder();
            var missing = finder.FindMissingNumber(nums);

            Console.WriteLine($"Missing Number: {missing}");
        }
    }



