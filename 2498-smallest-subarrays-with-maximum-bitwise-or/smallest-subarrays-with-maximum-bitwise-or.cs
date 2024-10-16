public class Solution
{
    public int[] SmallestSubarrays(int[] nums)
    {
        var maximum = 0;
        var lengths = new int[nums.Length];
        var current = new int[sizeof(int) * 8];

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            maximum |= nums[i];

            for (int j = 0; j < current.Length; j++)
            {
                if (((nums[i] ^ maximum) >> j & 1) == 0)
                    current[j] = 1;

                lengths[i] = Math.Max(lengths[i], current[j]++);
            }
        }

        return lengths;
    }
}