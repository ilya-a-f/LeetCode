public class Solution
{
    public IList<IList<int>> AggregateTimeSeries(
        int[][] series1, int[][] series2)
    {
        var span1 = series1.AsSpan();
        var span2 = series2.AsSpan();
        var n = span1.Length + span2.Length;
        var result = new List<IList<int>>(n);

        while (!span1.IsEmpty && !span2.IsEmpty)
        {
            var time = Math.Min(span1.Time, span2.Time);
            int[] aggregate = [time, span1.Value + span2.Value];
            result.Add(aggregate);

            if (span1.Time == time)
                span1 = span1[1..];

            if (span2.Time == time)
                span2 = span2[1..];
        }

        result.AddRange(span1);
        result.AddRange(span2);
        return result;
    }
}

public static class Extensions
{
    extension (Span<int[]> span)
    {
        public int Time  => span[0][0];
        public int Value => span[0][1];
    }
}