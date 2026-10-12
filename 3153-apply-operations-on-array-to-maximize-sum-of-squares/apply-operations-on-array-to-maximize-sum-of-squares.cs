public class Solution
{
    const int Size = sizeof(int) * 8;

    public int MaxSum(IList<int> nums, int k)
    {
        Span<int> freq = stackalloc int[Size];

        foreach (var num in nums)
        {
            var tmp = num;

            for (var i = 0; i < Size; i++)
            {
                if ((tmp & 1 << i) != 0)
                    freq[i] += 1;
            }
        }

        var result = 0L;

        while (k --> 0)
        {
            var num = 0;

            for (var i = 0; i < Size; i++)
            {
                if (freq[i] > 0)
                {
                    num |= 1 << i;
                    freq[i] -= 1;
                }
            }

            result += 1L * num * num;
            result %= 1_000_000_007;
        }

        return (int)result;
    }
}