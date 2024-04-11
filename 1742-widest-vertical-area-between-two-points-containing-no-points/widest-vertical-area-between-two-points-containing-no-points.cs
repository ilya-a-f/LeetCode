public class Solution
{
    public int MaxWidthOfVerticalArea(int[][] points)
    {
        Array.Sort(points, (a, b) => a[0].CompareTo(b[0]));
        return points.Zip(points.Skip(1)).Max(p => p.Second[0] - p.First[0]);
    }
}