public class Solution
{
    public int XorBeauty(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        const int Size = sizeof(int) * 8;
        Span<int> count = stackalloc int[Size];

        foreach (var num in nums)
        for (var i = 0; i < Size; i++)
            count[i] += (num >> i) & 1;

        for (var i = 0; i < Size; i++)
        {
            var c = count[i];
            var f = 2L * c * c * (n - c) + c * c * c;
            var bit = long.IsOddInteger(f) ? 1 : 0;
            result |= bit << i;
        }

        return result;
    }
}