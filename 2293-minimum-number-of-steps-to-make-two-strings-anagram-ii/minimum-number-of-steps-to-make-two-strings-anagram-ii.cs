public class Solution
{
    public int MinSteps(string s, string t)
    {
        var result = 0;
        Span<int> freq = stackalloc int['z' - 'a' + 1];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        foreach (var c in t)
            freq[c - 'a'] -= 1;

        foreach (var f in freq)
            result += Math.Abs(f);

        return result;
    }
}