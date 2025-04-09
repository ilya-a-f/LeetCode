public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        var lo = 1;
        var hi = nums.Length;

        while (lo < hi)
        {
            var n = (lo + hi) / 2;

            if (CheckDuplicate(n))
                lo = n + 1;
            else
                hi = n;
        }

        return lo;

        bool CheckDuplicate(int n)
        {
            for (int i = 0, count = 0; i < nums.Length; i++)
                if (nums[i] <= n && ++count > n)
                    return false;

            return true;
        }
    }
}