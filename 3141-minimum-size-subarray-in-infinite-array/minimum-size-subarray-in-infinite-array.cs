public class Solution
{
    public int MinSizeSubarray(int[] nums, int target)
    {
        var totalSum = 0L;
        foreach (var num in nums)
            totalSum += num;

        var sum = 0L;
        var result = int.MaxValue;
        var k = (int)(target / totalSum);
        target -= (int)(k * totalSum);

        for (int beg = 0, end = 0; beg < nums.Length || end < nums.Length; end++)
        {
            sum += nums[end % nums.Length];

            for (; sum > target; beg++)
                sum -= nums[beg % nums.Length];

            if (sum == target)
                result = Math.Min(result, end - beg + 1);
        }

        if (result == int.MaxValue)
            return -1;
        else
            return result + k * nums.Length;
    }
}