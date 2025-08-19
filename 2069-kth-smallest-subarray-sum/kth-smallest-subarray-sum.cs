public class Solution
{
    public int KthSmallestSubarraySum(int[] nums, int k)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CountSubarraysWithSumLessOrEqual(mid) >= k)
                right = mid;
            else
                left = mid + 1;                
        }

        return left;

        int CountSubarraysWithSumLessOrEqual(int max)
        {
            var sum = 0;
            var count = 0;

            for (int beg = 0, end = 0; end < nums.Length; end++)
            {
                sum += nums[end];

                for (; sum > max; beg++)
                    sum -= nums[beg];

                count += end - beg + 1;
            }

            return count;
        }
    }
}