public class Solution
{
    public int[] NumberOfLines(int[] widths, string s) => s
        .Select(ch => widths[ch - 'a'])
        .Aggregate(
            new { lines = 0, width = 0 },
            (r, width) => (r.width + width > 100) ?
                new { lines = r.lines + 1, width = width } :
                new { lines = r.lines,     width = width + r.width },
            (r) => new[] { r.lines + 1, r.width });
}