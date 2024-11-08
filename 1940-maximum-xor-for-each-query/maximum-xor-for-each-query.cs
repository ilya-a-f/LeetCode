public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        var maximum = (1 << maximumBit) - 1;
        var xor = nums.Aggregate((a, n) => a ^ n);

        return Enumerable.Range(0, nums.Length).Select(i =>
        {
            var k = xor ^ maximum;
            xor ^= nums[^(i + 1)];
            return k;
        }).ToArray();
    }
}