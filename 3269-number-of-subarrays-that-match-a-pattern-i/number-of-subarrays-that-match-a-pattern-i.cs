public class Solution
{
    public int CountMatchingSubarrays(int[] nums, int[] pattern)
    {
        var result = 0;
        var n = nums.Length;
        var m = pattern.Length;

        for (var i = 0; i + m < n; i++)
        {
            for (var k = 0; k < m; k++)
            {
                var diff = nums[i + k + 1] - nums[i + k];

                if (Math.Sign(diff) != pattern[k])
                    break;

                if (k + 1 == m)
                    result++;
            }
        }

        return result;
    }
}