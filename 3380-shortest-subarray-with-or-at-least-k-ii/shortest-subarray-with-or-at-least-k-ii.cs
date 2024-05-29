public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var bits = new int[nums.Length, sizeof(int) * 8];
        for (var i = 0; i < nums.Length; i++)
            for (var j = 0; j < sizeof(int) * 8; j++)
                bits[i, j] = nums[i] >> j & 1;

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
            Span<int> span = stackalloc int[sizeof(int) * 8];
            var or = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                or |= nums[i];

                for (var j = 0; j < sizeof(int) * 8; j++)
                    span[j] += bits[i, j];

                if (i - length >= 0)
                {
                    for (var j = 0; j < sizeof(int) * 8; j++)
                    {
                        span[j] -= bits[i - length, j];
                        if (span[j] == 0)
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