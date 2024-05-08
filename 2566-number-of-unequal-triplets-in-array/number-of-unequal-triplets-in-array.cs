public class Solution
{
    public int UnequalTriplets(int[] nums)
    {
        var result = 0;
        var freq = nums
            .GroupBy(num => num)
            .Select(g => g.Count())
            .ToArray();

        var left = 0;
        var right = nums.Length;

        foreach (var count in freq)
        {
            right -= count;
            result += left * count * right;
            left += count;
        }

        return result;
    }
}