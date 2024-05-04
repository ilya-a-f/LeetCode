public class Solution
{
    public bool CheckStraightLine(int[][] coordinates)
    {
        return coordinates.All(currentpoint =>
        {
            var x1 = coordinates[0][0];
            var y1 = coordinates[0][1];
            var x2 = coordinates[1][0];
            var y2 = coordinates[1][1];
            var x3 = currentpoint[0];
            var y3 = currentpoint[1];
            return (x2 - x1) * (y3 - y1) == (y2 - y1) * (x3 - x1);
        });        
    }
}