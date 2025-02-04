public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var acc = -nums.Sum(Convert.ToInt64);
        return nums.Take(nums.Length - 1)
            .Count(num => long.IsPositive(acc += num * 2));
    }
}