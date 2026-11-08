public class Solution
{
    public int XorBeauty(int[] nums)
    {
        var result = 0;
        var counts = new int[32];

        foreach (var num in nums)
        for (var i = 0; i < 32; i++)
            counts[i] += (num >> i) & 1;

        for (var i = 0; i < 32; i++)
            result |= (counts[i] & 1) << i;

        return result;
    }
}