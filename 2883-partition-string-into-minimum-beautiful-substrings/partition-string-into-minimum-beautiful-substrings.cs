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
        var result = int.MaxValue;

        if (TrySearch(s, partitions: 0))
            return result;
        else
            return -1;

        bool TrySearch(ReadOnlySpan<char> span, int partitions)
        {
            if (span.IsEmpty)
            {
                result = partitions;
                return true;
            }

            foreach (var candidate in PowersOf5)
            {
                if (candidate.Length > span.Length)
                    continue;

                if (!span.StartsWith(candidate))
                    continue;

                var rest = span.Slice(candidate.Length);
                if (TrySearch(rest, partitions + 1))
                    return true;
            }

            return false;
        }
    }
}