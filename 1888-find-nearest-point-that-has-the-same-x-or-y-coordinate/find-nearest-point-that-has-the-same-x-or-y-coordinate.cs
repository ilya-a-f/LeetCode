public class Solution
{
    public int NearestValidPoint(int x, int y, int[][] points)
    {
        var result =
            from i in Enumerable.Range(0, points.Length)
            let px = points[i][0]
            let py = points[i][1]
            where px == x || py == y
            orderby Math.Abs(px - x) + Math.Abs(py - y)
            select i;

        return result.FirstOrDefault(-1);
    }
}