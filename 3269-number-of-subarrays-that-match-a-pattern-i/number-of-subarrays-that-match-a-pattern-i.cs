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
                match &= pattern[k] switch
                {
                    +1 => nums[i + k + 1] >  nums[i + k],
                     0 => nums[i + k + 1] == nums[i + k],
                    -1 => nums[i + k + 1] <  nums[i + k],
                };
            }

            result += match ? 1 : 0;
        }

        return result;
    }
}