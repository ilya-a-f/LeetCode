public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        Array.Reverse(nums);
        var xor = nums.Aggregate((a, n) => a ^ n);
        var ans = nums.Select(num =>
        {
            var k = xor ^ ((1 << maximumBit) - 1);
            xor ^= num;
            return k;
        });

        return [..ans];
    }
}