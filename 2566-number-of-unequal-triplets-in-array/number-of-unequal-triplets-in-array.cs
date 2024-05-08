public class Solution
{
    public int UnequalTriplets(int[] nums)
    {
        var counter = nums
            .GroupBy(num => num)
            .Select(gr => gr.Count())
            .ToArray();

        var left = 0;
        var right = nums.Length;
        var result = 0;

        foreach (var count in counter)
        {
            right -= count;
            result += left * count * right;
            left += count;
        }

        return result;
    }
}