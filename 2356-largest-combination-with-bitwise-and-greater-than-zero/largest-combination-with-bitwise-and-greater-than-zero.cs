public class Solution
{
    public int LargestCombination(int[] candidates)
    {
        var result = 0;
        var size = sizeof(int) * 8;
        Span<int> freq = stackalloc int[size];

        foreach (var num in candidates)
        {
            for (var i = 0; i < size; i++)
            {
                freq[i] += num >> i & 1;
                result = Math.Max(result, freq[i]);
            }
        }

        return result;
    }
}