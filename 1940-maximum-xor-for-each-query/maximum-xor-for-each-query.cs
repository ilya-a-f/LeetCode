public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        var xor = 0;
        var result = new int[nums.Length];
        var maximum = (1 << maximumBit) - 1;

        for (var i = 0; i < nums.Length; i++)
            xor ^= nums[i];

        for (var i = 0; i < nums.Length; i++)
        {
            var k = xor ^ maximum;
            xor ^= nums[^(i + 1)];
            result[i] = k;
        }

        return result;
    }
}