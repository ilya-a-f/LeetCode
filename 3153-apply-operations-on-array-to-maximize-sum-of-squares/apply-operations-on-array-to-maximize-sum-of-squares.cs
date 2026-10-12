public class Solution
{
    const int Size = sizeof(int) * 8;

    public int MaxSum(IList<int> nums, int k)
    {
        var result = 0L;
        Span<int> freq = stackalloc int[Size];

        foreach (var num in nums)
        {
            for (var i = 0; i < Size; i++)
                freq[i] += num >> i & 1;
        }

        while (k --> 0)
        {
            var num = 0;

            for (var i = 0; i < Size; i++)
                num |= freq[i] --> 0 ? 1 << i : 0;

            result += 1L * num * num;
            result %= 1_000_000_007;
        }

        return (int)result;
    }
}