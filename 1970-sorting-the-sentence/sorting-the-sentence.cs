public class Solution
{
    public string SortSentence(string s)
    {
        var span = s.AsSpan();
        var count = span.Count(' ');
        Span<Range> ranges = stackalloc Range[count + 1];

        span.Split(ranges, ' ');
        ranges.Sort((r1, r2) => s[r1.End.Value - 1] - s[r2.End.Value - 1]);

        var result = new StringBuilder(span.Length);

        foreach (var range in ranges)
        {
            var (start, length) = range.GetOffsetAndLength(s.Length);
            var word = s.AsSpan(start, length - 1);
            result.Append(word);
            result.Append(' ');
        }

        result.Length -= 1;
        return result.ToString();
    }
}