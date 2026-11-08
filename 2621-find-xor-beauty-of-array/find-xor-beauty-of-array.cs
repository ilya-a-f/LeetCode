public class Solution
{
    public int XorBeauty(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        const int Size = sizeof(int) * 8;
        Span<int> count = stackalloc int[Size];

        for (var i = 0; i < Size; i++)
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