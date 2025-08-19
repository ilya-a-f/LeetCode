public class Solution
{
    public int KthSmallestSubarraySum(int[] nums, int k)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CountSubarraysWithSumLessOrEqual(mid) < k)
                left = mid + 1;
            else
                right = mid;
        }

        return left;

        int CountSubarraysWithSumLessOrEqual(int maxSum)
        {
            var curSum = 0;
            var count = 0;

            for (int beg = 0, end = 0; end < nums.Length; end++)
            {
                curSum += nums[end];

                for (; curSum > maxSum; beg++)
                    curSum -= nums[beg];

                count += end - beg + 1;
            }

            return count;
        }
    }
}