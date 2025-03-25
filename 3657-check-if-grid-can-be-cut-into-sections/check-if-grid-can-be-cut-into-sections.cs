public class Solution
{
    const int CutsLimit = 2;

    public bool CheckValidCuts(int n, int[][] rectangles) =>
        CheckValidCuts(rectangles.Select(r => (r[0], r[2]))) ||
        CheckValidCuts(rectangles.Select(r => (r[1], r[3])));

    bool CheckValidCuts(IEnumerable<(int start, int end)> intervals)
    {
        var cuts = 0;
        int? lastEnd = null;

        foreach (var interval in intervals.Order())
        {
            if (interval.start >= lastEnd && ++cuts >= CutsLimit)
                return true;

            lastEnd = Math.Max(lastEnd ?? int.MinValue, interval.end);
        }

        return false;
    }
}