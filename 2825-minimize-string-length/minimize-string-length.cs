public class Solution
{
    const int size = 'z' - 'a' + 1;

    public int MinimizedStringLength(string s)
    {
        Span<int> freq = stackalloc int[size];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        return size - freq.Count(0);
    }
}