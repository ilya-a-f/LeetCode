public class Solution
{
    public int MinimizeMax(int[] nums, int p)
    {
        if (p == 0)
            return 0;

        Array.Sort(nums);

        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckDifference(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CheckDifference(int diff)
        {
            var count = 0;

            for (var i = 1; i < nums.Length; i++)
            {
                if (Math.Abs(nums[i] - nums[i - 1]) <= diff)
                {
                    i += 1;
                    count += 1;

                    if (count >= p)
                        return true;
                }
            }

            return false;
        }
    }
}