public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        var xor = (1 << maximumBit) - 1;
        var ans = Array.ConvertAll(nums, num => xor ^= num);
        Array.Reverse(ans);
        return ans;
    }
}