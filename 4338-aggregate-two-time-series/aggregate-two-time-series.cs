public class Solution
{
    public IList<IList<int>> AggregateTimeSeries(
        int[][] series1, int[][] series2)
    {
        var span1 = series1.AsSpan();
        var span2 = series2.AsSpan();
        var result = new List<IList<int>>();

        while (!span1.IsEmpty && !span2.IsEmpty)
        {
            var time = Math.Min(span1.Time(), span2.Time());
            result.Add([time, span1.Value() + span2.Value()]);

            if (span1.Time() == time)
                span1 = span1.Slice(1);

            if (span2.Time() == time)
                span2 = span2.Slice(1);
        }

        result.AddRange(span1);
        result.AddRange(span2);
        return result;
    }
}

public static class Extesions
{
    public static int Time(this Span<int[]> span) => span[0][0];

    public static int Value(this Span<int[]> span) => span[0][1];
}