public class Solution
{
    public int MinSubArrayLen(int target, int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return CheckLength(left) ? left : 0;

        bool CheckLength(int len)
        {
            var sum = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                sum += nums[i];
                
                if (i >= len)
                    sum -= nums[i - len];

                if (sum >= target)
                    return true;
            }

            return false;
        }
    }
}