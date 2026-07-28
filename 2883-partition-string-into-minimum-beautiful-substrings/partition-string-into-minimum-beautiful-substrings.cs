public class Solution
{
    const int MaxLength = 15;
    static List<string> PowersOf5 = new List<string>();

    static Solution()
    {
        for (var value = 1; int.Log2(value) < MaxLength; value *= 5)
        {
            var binStr = Convert.ToString(value, 2);
            PowersOf5.Add(binStr);
        }

        PowersOf5.Reverse();
    }

    public int MinimumBeautifulSubstrings(string s)
    {
        return TryPartition(span: s, parts: 0);

        static int TryPartition(ReadOnlySpan<char> span, int parts)
        {
            if (span.IsEmpty)
                return parts;

            foreach (var candidate in PowersOf5)
            {
                if (candidate.Length > span.Length)
                    continue;

                if (!span.StartsWith(candidate))
                    continue;

                var rest = span.Slice(candidate.Length);
                var result = TryPartition(rest, parts + 1);
                if (result != -1)
                    return result;
            }

            return -1;
        }
    }
}