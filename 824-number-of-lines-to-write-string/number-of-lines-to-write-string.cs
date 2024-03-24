public class Solution
{
    public int[] NumberOfLines(int[] widths, string s) => s
        .Select(c => widths[c - 'a'])
        .Aggregate(
            (l: 0, w: 0),
            (r, w) => (r.w + w > 100) ? (r.l + 1, w) : (r.l, r.w + w),
            (r) => new[] { r.l + (r.w > 0 ? 1 : 0), r.w });
}