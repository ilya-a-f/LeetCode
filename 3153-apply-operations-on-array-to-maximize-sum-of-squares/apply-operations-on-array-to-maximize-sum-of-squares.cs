public class Solution
{
    public int MaxSum(IList<int> nums, int k)
    {
        var result = 0L;
        const int size = sizeof(int) * 8;
        Span<int> freq = stackalloc int[size];

        foreach (var num in nums)
        {
            for (var i = 0; i < size; i++)
                freq[i] += num >> i & 1;
        }

        while (k --> 0)
        {
            var num = 0;

            for (var i = 0; i < size; i++)
                num |= freq[i] --> 0 ? 1 << i : 0;

            result += 1L * num * num;
            result %= 1_000_000_007;
        }

        return (int)result;
    }
}