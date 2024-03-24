public class Solution
{
    public int[] NumberOfLines(int[] widths, string s) => s
        .Select(c => widths[c - 'a'])
        .Aggregate(
            (l: 1, w: 0),
            (r, w) => (r.w + w > 100) ? (r.l + 1, w) : (r.l, r.w + w),
            (r) => new[] { r.l, r.w });
}