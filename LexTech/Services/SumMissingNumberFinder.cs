namespace LexTech.Services;

public class SumMissingNumberFinder : IMissingNumberFinder
{
    public int FindMissingNumber(int[] nums)
    {
        var n = nums.Length;
        var expectedSum = n * (n + 1) / 2;
        var actualSum = nums.Sum();
        return expectedSum - actualSum;
    }
}