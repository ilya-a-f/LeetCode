public class Solution
{
    public int AreaOfMaxDiagonal(int[][] dimensions) => dimensions
        .Select(d =>
        (
            Diag: Math.Sqrt(Math.Pow(d[0], 2) + Math.Pow(d[1], 2)),
            Area: d[0] * d[1]
        ))
        .MaxBy(d => d).Area;
}