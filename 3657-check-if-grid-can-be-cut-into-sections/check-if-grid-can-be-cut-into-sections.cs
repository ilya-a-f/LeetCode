public class Solution
{
    const int CutsLimit = 2;

    public bool CheckValidCuts(int n, int[][] rectangles) =>
        CheckValidCuts(rectangles.Select(r => (r[0], r[2]))) ||
        CheckValidCuts(rectangles.Select(r => (r[1], r[3])));

    bool CheckValidCuts(IEnumerable<(int start, int end)> intervals)
    {
        var last = 0;
        var cuts = 0;

        foreach (var interval in intervals.Order())
        {
            if (interval.start >= last && interval.start != 0 && ++cuts >= CutsLimit)
                return true;
                
            last = Math.Max(last, interval.end);
        }

        return false;
    }
}