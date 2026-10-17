public class Solution
{
    public IList<IList<int>> AggregateTimeSeries(
        int[][] series1, int[][] series2)
    {
        int i1 = 0, i2 = 0;
        var result = new List<IList<int>>();

        while (i1 < series1.Length && i2 < series2.Length)
        {
            var time1 = series1[i1][0];
            var time2 = series2[i2][0];
            var minTime = Math.Min(time1, time2);
            var value = series1[i1][1] + series2[i2][1];

            if (series1[i1][0] == minTime)
                i1 += 1;

            if (series2[i2][0] == minTime)
                i2 += 1;

            result.Add([minTime, value]);
        }

        for (; i1 < series1.Length; i1++)
            result.Add(series1[i1]);

        for (; i2 < series2.Length; i2++)
            result.Add(series2[i2]);

        return result;
    }
}