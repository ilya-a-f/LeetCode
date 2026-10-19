public class Solution
{
    public IList<int> MinAvailableDuration(
        int[][] slots1, int[][] slots2, int duration)
    {
        var span1 = slots1.AsSpan();
        var span2 = slots2.AsSpan();
        span1.Sort((a, b) => a[0] - b[0]);
        span2.Sort((a, b) => a[0] - b[0]);

        while (!span1.IsEmpty && !span2.IsEmpty)
        {
            var start = Math.Max(span1.Start, span2.Start);
            var end = Math.Min(span1.End, span2.End);

            if (start + duration <= end)
                return new int[] { start, start + duration };

            if (span1.End < span2.End)
                span1 = span1.Slice(1);
            else
                span2 = span2.Slice(1);
        }

        return Array.Empty<int>();
    }
}

public static class Extensions
{
    extension (Span<int[]> span)
    {
        public int Start => span[0][0];
        public int End   => span[0][1];
    }
}