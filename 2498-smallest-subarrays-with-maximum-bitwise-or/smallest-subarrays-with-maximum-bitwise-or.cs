public class Solution
{
    public int[] SmallestSubarrays(int[] nums)
    {
        var maximum = 0;
        var results = new int[nums.Length];
        Span<int> lengths = stackalloc int[sizeof(int) * 8];

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            maximum |= nums[i];

            for (int j = 0; j < lengths.Length; j++)
            {
                if ((maximum & ~nums[i] & 1 << j) == 0)
                    lengths[j] = 0;

                results[i] = Math.Max(results[i], ++lengths[j]);
            }
        }

        return results;
    }
}