public class Solution
{
    public int MinimumLength(string s)
    {
        Span<int> freq = new int['z' - 'a' + 1];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        var result = s.Length;

        foreach (var f in freq)
        {
            if (f > 2)
            {
                result -= (f - 1) / 2 * 2;
            }
        }

        return result;
    }
}