public class Solution
{
    public int CountMatchingSubarrays(int[] nums, int[] pattern)
    {
        var result = 0;
        var n = nums.Length;
        var m = pattern.Length;

        for (var i = 0; i < n - m; i++)
        {
            var match = true;

            for (var k = 0; k < m && match; k++)
            {
                var diff = nums[i + k + 1] - nums[i + k];
                match &= pattern[k] == Math.Sign(diff);
            }

            result += match ? 1 : 0;
        }

        return result;
    }
}