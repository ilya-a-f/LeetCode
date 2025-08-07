public class Solution
{
    public int MinSizeSubarray(int[] nums, int target)
    {
        var totalSum = 0L;
        foreach (var num in nums)
            totalSum += num;

        var result = int.MaxValue;
        int beg = 0, end = 0, sum = 0;
        var div = (int)(target / totalSum);
        var mod = (int)(target % totalSum);

        for (; beg < nums.Length; end++)
        {
            sum += nums[end % nums.Length];

            for (; sum > mod; beg++)
                sum -= nums[beg % nums.Length];

            if (sum == mod)
                result = Math.Min(result, end - beg + 1);
        }

        if (result == int.MaxValue)
            return -1;

        return result + div * nums.Length;
    }
}