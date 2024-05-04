public class Solution
{
    public bool CheckStraightLine(int[][] coordinates)
    {
        var x1 = coordinates[0][0];
        var y1 = coordinates[0][1];
        var x2 = coordinates[1][0];
        var y2 = coordinates[1][1];

        return coordinates.All(p =>
            (x2 - x1) * (p[1] - y1) == (y2 - y1) * (p[0] - x1));
    }
}