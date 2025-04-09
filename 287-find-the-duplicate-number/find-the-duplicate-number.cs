public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        var lo = 1;
        var hi = nums.Length;

        while (lo < hi)
        {
            var k = lo + (hi - lo) / 2;

            if (CheckCandidate(k))
                lo = k + 1;
            else
                hi = k;
        }

        return lo;

        bool CheckCandidate(int k)
        {
            for (int i = 0, count = 0; i < nums.Length; i++)
                if (nums[i] <= k && ++count > k)
                    return false;

            return true;
        }
    }
}