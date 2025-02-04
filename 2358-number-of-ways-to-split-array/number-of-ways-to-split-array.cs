public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var acc = -nums.Sum(Convert.ToInt64);

        return nums
            .Take(nums.Length - 1)
            .Select(num => acc += num * 2)
            .Count(long.IsPositive);
    }
}