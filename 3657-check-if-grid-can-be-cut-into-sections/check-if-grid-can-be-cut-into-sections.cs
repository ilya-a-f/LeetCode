public class Solution
{
    public bool CheckValidCuts(int n, int[][] rectangles)
    {
        var canX = GetSlices(GetXIntervals()).Take(2).Count() >= 2;
        var canY = GetSlices(GetYIntervals()).Take(2).Count() >= 2;
        return canX || canY;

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