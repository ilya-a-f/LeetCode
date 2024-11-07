public class Solution
{
    public int LargestCombination(int[] candidates)
    {
        Span<int> freq = stackalloc int[sizeof(int) * 8];
        var result = 0;

        foreach (var num in candidates)
        {
            for (var i = 0; i < sizeof(int) * 8; i++)
            {
                freq[i] += num >> i & 1;
                result = Math.Max(result, freq[i]);
            }
        }

        return result;
    }
}