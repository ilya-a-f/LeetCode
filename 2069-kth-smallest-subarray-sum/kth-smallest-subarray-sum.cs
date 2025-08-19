public class Solution
{
    public int KthSmallestSubarraySum(int[] nums, int k)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CountSubarraySum(mid) < k)
                left = mid + 1;
            else
                right = mid;
        }

        return left;

        long CountSubarraySum(int sum)
        {
            var cur = 0;
            var count = 0L;

            for (int beg = 0, end = 0; end < nums.Length; end++)
            {
                cur += nums[end];

                for (; cur > sum; beg++)
                    cur -= nums[beg];

                count += end - beg + 1;
            }

            return count;
        }
    }
}