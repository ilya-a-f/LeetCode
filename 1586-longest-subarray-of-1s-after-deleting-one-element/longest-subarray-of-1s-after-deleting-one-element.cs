public class Solution
{
    public int LongestSubarray(int[] nums)
    {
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

        bool CheckLength(int length)
        {
            var count = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                count += nums[i];

                if (i - length - 1 >= 0)
                    count -= nums[i - length - 1];

                if (i >= length && count >= length)
                    return true;
            }

            return false;
        }
    }
}