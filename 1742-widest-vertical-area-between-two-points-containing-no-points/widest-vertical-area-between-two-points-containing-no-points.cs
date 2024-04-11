public class Solution
{
    public int MaxWidthOfVerticalArea(int[][] points)
    {
        Array.Sort(points, (a, b) => a[0].CompareTo(b[0]));
        return points.Skip(1).Zip(points).Max(p => p.First[0] - p.Second[0]);
    }
}