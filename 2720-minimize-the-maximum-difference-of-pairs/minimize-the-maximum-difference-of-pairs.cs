public class Solution
{
    public int MinimizeMax(int[] nums, int p)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums[^1] - nums[0];

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckDifference(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        bool CheckDifference(int diff)
        {
            var count = 0;

            for (var i = 1; count < p && i < nums.Length; i++)
            {
                if (nums[i] - nums[i - 1] <= diff)
                {
                    count += 1;
                    i += 1;
                }
            }

            return count == p;
        }
    }
}