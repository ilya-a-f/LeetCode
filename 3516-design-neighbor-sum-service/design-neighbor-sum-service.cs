public class neighborSum
{
    private List<int> adjacentSums = new();
    private List<int> diagonalSums = new();

    public neighborSum(int[][] grid)
    {
        var n = grid.Length;

        adjacentSums.EnsureCapacity(n * n);
        diagonalSums.EnsureCapacity(n * n);

        adjacentSums.AddRange(Enumerable.Repeat(0, n * n));
        diagonalSums.AddRange(Enumerable.Repeat(0, n * n));

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            var value = grid[i][j];

            adjacentSums[value] =
                + GetValueOrDefault(i - 1, j    )
                + GetValueOrDefault(i + 1, j    )
                + GetValueOrDefault(i    , j - 1)
                + GetValueOrDefault(i    , j + 1);

            diagonalSums[value] =
                + GetValueOrDefault(i - 1, j - 1)
                + GetValueOrDefault(i + 1, j - 1)
                + GetValueOrDefault(i - 1, j + 1)
                + GetValueOrDefault(i + 1, j + 1);
        }

        int GetValueOrDefault(int i, int j) => grid
            .ElementAtOrDefault(i) ?
            .ElementAtOrDefault(j) ?? 0;
    }

    public int AdjacentSum(int value) => adjacentSums[value];

    public int DiagonalSum(int value) => diagonalSums[value];
}