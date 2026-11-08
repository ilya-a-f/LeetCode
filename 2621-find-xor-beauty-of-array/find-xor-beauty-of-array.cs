public class Solution
{
    public int XorBeauty(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var counts = new int[32];

        foreach (var num in nums)
        {
            for (var i = 0; i < 32; i++)
            {
                counts[i] += (num >> i) & 1;
            }
        }

        for (var i = 0; i < 32; i++)
        {
            var c = counts[i];
            var f = 2L * c * c * (n - c) + c * c * c;
            var bit = long.IsOddInteger(f) ? 1 : 0;
            result |= bit << i;
        }

        return result;
    }
}