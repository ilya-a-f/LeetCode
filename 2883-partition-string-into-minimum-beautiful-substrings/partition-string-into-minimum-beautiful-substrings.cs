public class Solution
{
    static List<string> PowersOf5 = InitPowersOf5(maxLength: 15);

    public int MinimumBeautifulSubstrings(string s)
    {
        var result = null as int?;
        Search(span: s, parts: 0);

        return result ?? -1;

        void Search(ReadOnlySpan<char> span, int parts)
        {
            if (span.IsEmpty)
            {
                result = Math.Min(result ?? int.MaxValue, parts);
                return;
            }

            foreach (var candidate in PowersOf5)
            {
                var comparison = StringComparison.Ordinal;
                if (!span.StartsWith(candidate, comparison))
                    continue;

                var rest = span.Slice(candidate.Length);
                Search(rest, parts + 1);
            }
        }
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