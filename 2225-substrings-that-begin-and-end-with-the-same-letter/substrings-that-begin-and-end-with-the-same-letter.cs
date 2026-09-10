public class Solution
{
    public long NumberOfSubstrings(string s)
    {
        var result = 1L * s.Length;
        Span<int> freq = stackalloc int['z' - 'a' + 1];

        foreach (var c in s)
            result += freq[c - 'a']++;

        return result;
    }
}