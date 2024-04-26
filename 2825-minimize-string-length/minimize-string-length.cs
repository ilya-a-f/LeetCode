public class Solution
{
    public int MinimizedStringLength(string s)
    {
        Span<int> freq = stackalloc int['z' - 'a' + 1];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        return 'z' - 'a' + 1 - freq.Count(0);
    }
}