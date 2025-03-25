public class Solution
{
    public bool CheckValidCuts(int n, int[][] rectangles)
    {
        var x = GetSlices(GetXIntervals());
        var y = GetSlices(GetYIntervals());
        return x.Take(2).Count() >= 2 || y.Take(2).Count() >= 2;

        IEnumerable<int> GetSlices(IEnumerable<(int start, int end)> intervals)
        {
            var last = 0;

            foreach (var interval in intervals)
            {
                if (interval.start >= last && interval.start != 0)
                    yield return interval.start;

                last = Math.Max(last, interval.end);
            }
        }

        IEnumerable<(int start, int end)> GetXIntervals() =>
            rectangles.Select(r => (r[0], r[2])).Order();
        
        IEnumerable<(int start, int end)> GetYIntervals() =>
            rectangles.Select(r => (r[1], r[3])).Order();
    }
}