public class Solution
{
    static List<string> PowersOf5 = InitPowersOf5(maxLength: 15);

    public int MinimumBeautifulSubstrings(string s) =>
        MinimumBeautifulSubstrings(s, parts: 0);

    public int MinimumBeautifulSubstrings(ReadOnlySpan<char> s, int parts)
    {
        foreach (var candidate in PowersOf5)
        {
            if (!s.StartsWith(candidate, StringComparison.Ordinal))
                continue;

            var rest = s.Slice(candidate.Length);
            if (rest.IsEmpty)
                return parts + 1;
            
            if (rest[0] == '0')
                continue;

            var result = MinimumBeautifulSubstrings(rest, parts + 1);
            if (result != -1)
                return result;
        }

        return -1;
    }

    static List<string> InitPowersOf5(int maxLength)
    {
        var powersOf5 = new List<string>();

        for (var val = 1; int.Log2(val) < maxLength; val *= 5)
        {
            var bin = Convert.ToString(val, 2);
            powersOf5.Add(bin);
        }

        powersOf5.Reverse();
        return powersOf5;
    }
}