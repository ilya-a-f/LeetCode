public class Solution
{
    public int[] SmallestSubarrays(int[] nums)
    {
        var maximum = 0;
        var lengths = new int[nums.Length];
        var current = new int[sizeof(int) * 8];

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            var length = 0;
            maximum |= nums[i];
            var diff = nums[i] ^ maximum;

            for (var j = 0; j < current.Length; j++)
            {
                current[j] = ((diff & 1 << j) != 0) ? current[j] + 1 : 1;
                length = Math.Max(length, current[j]);
            }

            lengths[i] = length;
        }

        return lengths;
    }
}