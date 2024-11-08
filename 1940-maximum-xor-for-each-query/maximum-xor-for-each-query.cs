public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        var xor = 0;
        foreach (var num in nums)
            xor ^= num;
        
        var k = (1 << maximumBit) - 1;

        var result = new int[nums.Length];
        for (var i = 1; i <= nums.Length; i++)
        {
            result[i - 1] = xor ^ k;
            xor ^= nums[^i];
        }

        return result;
    }
}