public class Solution
{
    const int CutsLimit = 2;

    public bool CheckValidCuts(int n, int[][] rectangles) =>
        CheckValidCuts(rectangles.Select(r => (r[0], r[2]))) ||
        CheckValidCuts(rectangles.Select(r => (r[1], r[3])));

    public bool CheckValidCuts(IEnumerable<(int start, int end)> intervals)
    {
        var cuts = 0;
        var lastEnd = 0;

        foreach (var interval in intervals.Order())
        {
            if (interval.start >= lastEnd && ++cuts > CutsLimit)
                return true;

            lastEnd = Math.Max(lastEnd, interval.end);
        }

        return false;
    }
}