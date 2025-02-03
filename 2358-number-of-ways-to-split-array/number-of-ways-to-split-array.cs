public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var sum = nums.Sum(Convert.ToInt64);
        var acc = 0L;

        return nums
            .Take(nums.Length - 1)
            .Select(num => acc += num)
            .Count(acc => acc >= sum - acc);
    }
}