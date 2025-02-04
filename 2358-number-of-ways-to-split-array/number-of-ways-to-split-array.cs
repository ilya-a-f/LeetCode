public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var s = -nums.Sum(Convert.ToInt64);
        return nums.Take(nums.Length - 1).Count(n => (s += 2 * n) >= 0);
    }
}