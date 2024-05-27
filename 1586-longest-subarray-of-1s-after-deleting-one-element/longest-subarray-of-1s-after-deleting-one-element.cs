public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var res = CheckLength(mid);
            Console.WriteLine($"mid={mid} res={res}");

            if (res)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckLength(int length)
        {
            var ones = 0;
            var zeros = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                ones += nums[i];
                zeros += 1 - nums[i];

                if (i - length - 1 >= 0)
                {
                    ones -= nums[i - length - 1];
                    zeros -= 1 - nums[i - length - 1];
                }

                if (ones == length && zeros == 1 || ones == length + 1)
                    return true;
            }

            return false;
        }
    }
}