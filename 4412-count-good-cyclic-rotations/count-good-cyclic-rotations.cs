public class Solution
{
    public int CountGoodRotations(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var mid = nums.Length / 2;
        var sumL = Sum(nums.AsSpan(..mid));
        var sumR = Sum(nums.AsSpan(mid..));

        for (var i = 0; i < n; i++)
        {
            var j = (i + mid) % n;

            sumL += nums[j] - nums[i];
            sumR += nums[i] - nums[j];

            if (sumL > sumR)
                result++;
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