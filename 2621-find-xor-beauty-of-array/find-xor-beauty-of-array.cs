public class Solution
{
    // (a|b)&c = ?
    // ~~~~~~~~~~~
    // (0,0,0) = 0
    // (0,0,1) = 0
    // (0,1,0) = 0
    // (0,1,1) = 1 -> (n - c) * c * c
    // (1,0,0) = 0
    // (1,0,1) = 1 -> c * (n - c) * c
    // (1,1,0) = 0
    // (1,1,1) = 1 -> c * c * c

    public int XorBeauty(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < sizeof(int) * 8; i++)
        {
            var c = 0L;

            foreach (var num in nums)
                c += (num >> i) & 1;

            var f = 2 * c * c * (n - c) + c * c * c;
            var bit = long.IsOddInteger(f) ? 1 : 0;
            result |= bit << i;
        }

        return result;
    }
}