public class Solution
{
    public int LongestOnes(int[] nums, int k)
    {
        var left = 0;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (TrySubarrayLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool TrySubarrayLength(int length)
        {
            var count = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                count += nums[i];

                if (i - length >= 0)
                    count -= nums[i - length];

                if (count + k >= length)
                    return true;
            }

            return false;
        }
    }
}