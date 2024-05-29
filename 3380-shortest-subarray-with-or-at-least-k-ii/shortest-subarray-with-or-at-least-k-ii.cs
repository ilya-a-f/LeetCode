public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var left = 1;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left > nums.Length ? -1 : left;

        bool CheckLength(int length)
        {
            var or = 0;
            Span<int> count = stackalloc int[sizeof(int) * 8];

            for (var i = 0; i < nums.Length; i++)
            {
                or |= nums[i];

                for (var j = 0; j < sizeof(int) * 8; j++)
                {
                    count[j] += nums[i] >> j & 1;

                    if (i - length >= 0)
                    {
                        count[j] -= nums[i - length] >> j & 1;

                        if (count[j] == 0)
                            or &= ~(1 << j);
                    }
                }

                if (or >= k)
                    return true;
            }

            return false;
        }
    }
}