public class Solution
{
    public int[][] KClosest(int[][] points, int k)
    {
        var result =
            from point in points
            let x = point[0]
            let y = point[1]
            orderby Math.Sqrt(x * x + y * y)
            select point;

        return result.Take(k).ToArray();
    }
}