public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var a = -nums.Sum(Convert.ToInt64);
        return nums.Take(nums.Length - 1).Count(n => (a += n * 2) >= 0);
    }
}