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
            if (span.IsEmpty || parts >= result)
            {
                result = Math.Min(parts, result ?? int.MaxValue);
                return;
            }

            foreach (var candidate in PowersOf5)
            {
                if (span.StartsWith(candidate, StringComparison.Ordinal))
                {
                    var rest = span.Slice(candidate.Length);
                    Search(rest, parts + 1);
                }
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

        //powersOf5.Reverse();
        return powersOf5;
    }
}