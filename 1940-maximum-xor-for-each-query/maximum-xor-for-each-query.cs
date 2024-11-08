public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        var result = new int[nums.Length];
        var maximum = (1 << maximumBit) - 1;

        var xor = nums.Aggregate((a, n) => a ^ n);

        for (var i = 0; i < nums.Length; i++)
        {
            var k = xor ^ maximum;
            xor ^= nums[^(i + 1)];
            result[i] = k;
        }

        return result;
    }
}