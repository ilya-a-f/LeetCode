public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var acc = 0L;
        var sum = nums.Sum(Convert.ToInt64);
        var result = 0;

        for (var i = 0; i < nums.Length - 1; i++)
            if ((acc += nums[i]) >= sum - acc)
                result += 1;

        return result;
    }
}