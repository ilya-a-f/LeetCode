public class Solution
{
    public int CountGoodRotations(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var mid = nums.Length / 2;
        var sum1 = Sum(nums.AsSpan(..mid));
        var sum2 = Sum(nums.AsSpan(mid..));

        for (var i = 0; i < n; i++)
        {
            result += sum1 > sum2 ? 1 : 0;

            var j = (i + n / 2) % n;
            sum1 += nums[j] - nums[i];
            sum2 += nums[i] - nums[j];
        }

        return result;

        long Sum(Span<int> span)
        {
            var sum = 0L;

            foreach (var num in span)
                sum += num;
            
            return sum;
        }
    }
}