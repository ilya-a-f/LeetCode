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

            if (CheckFreq(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckFreq(int len)
        {
            var sum = 0L;

            for (var i = 0; i < nums.Length; i++)
            {
                if (i - len >= 0)
                    sum -= nums[i - len];

                if (i >= len - 1)
                {
                    var ops = 1L * nums[i] * (len - 1) - sum;
                    if (ops <= k)
                        return true;
                }

                sum += nums[i];
            }

            return false;
        }
    }
}