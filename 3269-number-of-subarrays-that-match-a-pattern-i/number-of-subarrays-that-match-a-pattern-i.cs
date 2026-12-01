public class Solution
{
    public int CountMatchingSubarrays(int[] nums, int[] pattern)
    {
        var m = pattern.Length;
        var n = nums.Length;
        var result = 0;
        var j = n - m;

        for (var i = 0; i < j; i++)
        for (var k = 0; k < m; k++)
        {
            var diff = nums[i + k + 1] - nums[i + k];

            if (pattern[k] != Math.Sign(diff))
                break;

            if (k + 1 == m)
                result += 1;
        }

        return result;
    }
}