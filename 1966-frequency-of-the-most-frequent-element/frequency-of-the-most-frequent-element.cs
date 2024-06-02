public class Solution
{
    public int MaxFrequency(int[] nums, int k)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckLength(int len)
        {
            var sum = 0L;

            for (var i = 0; i < nums.Length; i++)
            {
                sum += nums[i];

                if (i - len >= 0)
                    sum -= nums[i - len];

                var ops = 1L * nums[i] * len - sum;

                if (i >= len - 1 && ops <= k)
                    return true;
            }

            return false;
        }
    }
}