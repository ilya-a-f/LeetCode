public class Solution
{
    public int[] SmallestSubarrays(int[] nums)
    {
        var maximum = 0;
        var results = new int[nums.Length];
        var lengths = new int[sizeof(int) * 8];

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            maximum |= nums[i];

            for (var j = 0; j < lengths.Length; j++)
            {
                if (((~nums[i] & maximum) >> j & 1) != 0)
                    lengths[j] += 1;
                else
                    lengths[j] = 1;

                results[i] = Math.Max(results[i], lengths[j]);
            }
        }

        return results;
    }
}