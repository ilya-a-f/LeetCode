public class Solution
{
    public int NumMagicSquaresInside(int[][] grid) =>
    (
        from i in Enumerable.Range(0, Math.Max(0, grid.Length - 2))
        from j in Enumerable.Range(0, Math.Max(0, grid[i].Length - 2))
        let hash = Hash(
                grid[i + 0][j], grid[i + 0][j + 1], grid[i + 0][j + 2],
                grid[i + 1][j], grid[i + 1][j + 1], grid[i + 1][j + 2],
                grid[i + 2][j], grid[i + 2][j + 1], grid[i + 2][j + 2])
        where magicSquares.Contains(hash)
        select (i, j)
    ).Count();

    private static long Hash(params int[] vals) =>
        vals.Select((val, i) => 1L * val << (i << 2)).Sum();

    private static HashSet<long> magicSquares = new()
    {
        Hash(2, 7, 6, 9, 5, 1, 4, 3, 8),
        Hash(2, 9, 4, 7, 5, 3, 6, 1, 8),
        Hash(4, 3, 8, 9, 5, 1, 2, 7, 6),
        Hash(4, 9, 2, 3, 5, 7, 8, 1, 6),
        Hash(6, 1, 8, 7, 5, 3, 2, 9, 4),
        Hash(6, 7, 2, 1, 5, 9, 8, 3, 4),
        Hash(8, 1, 6, 3, 5, 7, 4, 9, 2),
        Hash(8, 3, 4, 1, 5, 9, 6, 7, 2),
    };
}