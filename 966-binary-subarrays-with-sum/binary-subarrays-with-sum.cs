public class Solution
{
    public int NumSubarraysWithSum(int[] nums, int goal)
    {
        var result = 0;
        var current1 = 0;
        var current2 = 0;
        var beg1 = 0;
        var beg2 = 0;

        for (var end = 0; end < nums.Length; end++)
        {
            current1 += nums[end];
            current2 += nums[end];

            while (current1 > goal && beg1 <= end)
                current1 -= nums[beg1++];

            while (current2 >= goal && beg2 <= end)
                current2 -= nums[beg2++];

            result += beg2 - beg1;
        }

        return result;
    }
}