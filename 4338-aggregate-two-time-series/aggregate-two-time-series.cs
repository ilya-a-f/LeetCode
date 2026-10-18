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
            var time = Math.Min(span1[0][0], span2[0][0]);
            var value = span1[0][1] + span2[0][1];

            if (span1[0][0] == time)
                span1 = span1.Slice(1);

            if (span2[0][0] == time)
                span2 = span2.Slice(1);

            result.Add([time, value]);
        }

        result.AddRange(span1);
        result.AddRange(span2);
        return result;
    }
}