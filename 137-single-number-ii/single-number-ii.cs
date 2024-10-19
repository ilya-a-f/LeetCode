public class Solution
{
    public int SingleNumber(int[] nums)
    {
        var size = sizeof(int) * 8;
        Span<int> counter = stackalloc int[size];

        foreach (var num in nums)
        {
            for (var i = 0; i < counter.Length; i++)
                counter[i] += num >> i & 1;
        }

        var result = 0;

        for (var i = 0; i < counter.Length; i++)
            result |= (counter[i] % 3 != 0) ? 1 << i : 0;

        return result;
    }
}