public class Solution
{
    static List<string> PowersOf5 = InitPowersOf5(maxLength: 15);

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

    public int MinimumBeautifulSubstrings(string s)
    {
        return TryPartition(span: s, parts: 0);

        static int TryPartition(ReadOnlySpan<char> span, int parts)
        {
            foreach (var candidate in PowersOf5)
            {
                if (!span.StartsWith(candidate, StringComparison.Ordinal))
                    continue;

                var rest = span.Slice(candidate.Length);
                if (rest.IsEmpty)
                    return parts + 1;

                var result = TryPartition(rest, parts + 1);
                if (result != -1)
                    return result;
            }

            return -1;
        }
    }
}