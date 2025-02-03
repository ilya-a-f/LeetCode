public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var acc = 0L;
        var sum = nums.Sum(Convert.ToInt64);
        var result = 0;

        foreach (var num in nums.AsSpan(..^1))
            result += ((acc += num) >= sum - acc) ? 1 : 0;

        return result;
    }
}