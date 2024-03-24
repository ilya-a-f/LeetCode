public class Solution
{
    public int[] NumberOfLines(int[] widths, string s) => s
        .Select(c => widths[c - 'a'])
        .Aggregate((lines: 0, width: 0), (a, width) =>
            (a.width + width > 100) ? (a.lines + 1, width) : (a.lines, a.width + width),
            a => new int[] { a.lines + 1, a.width });
}