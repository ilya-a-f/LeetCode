public class Solution
{
    public int LongestNiceSubarray(int[] nums)
    {
        int beg = 0, end = 0;
        int mask = 0, res = 0;

        while (end < nums.Length)
        {
            while ((mask & nums[end]) != 0)
                mask ^= nums[beg++];

            mask |= nums[end++];
            res = Math.Max(res, end - beg);
        }

        return res;
    }
}