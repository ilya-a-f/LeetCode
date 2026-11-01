public class Solution
{
    public int MinimumLength(string s)
    {
        var result = 0;
        Span<int> freq = new int['z' - 'a' + 1];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        foreach (var f in freq)
            result += Math.Sign(f) * (2 - f % 2);

        return result;
    }
}