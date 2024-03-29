public class Solution
{
    public int AreaOfMaxDiagonal(int[][] dimensions) => dimensions
        .Select(dim =>
        (
            Diag: Math.Sqrt(Math.Pow(dim[0], 2) + Math.Pow(dim[1], 2)),
            Area: dim[0] * dim[1]
        ))
        .MaxBy(d => d)
        .Area;
}