public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        var xor = nums.Aggregate((a, n) => a ^ n);

        var ans = Enumerable.Range(0, nums.Length).Select(i =>
        {
            var k = xor ^ ((1 << maximumBit) - 1);
            xor ^= nums[^(i + 1)];
            return k;
        });

        return [..ans];
    }
}