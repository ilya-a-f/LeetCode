public class neighborSum
{
    Dictionary<int, int> adjacentSumDict;
    Dictionary<int, int> diagonalSumDict;

    public neighborSum(int[][] grid)
    {
        var n = grid.Length;

        adjacentSumDict = new(n * n);
        diagonalSumDict = new(n * n);

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            var value = grid[i][j];

            adjacentSumDict[value] =
                + GetValueOrDefault(i - 1, j    )
                + GetValueOrDefault(i + 1, j    )
                + GetValueOrDefault(i    , j - 1)
                + GetValueOrDefault(i    , j + 1);

            diagonalSumDict[value] =
                + GetValueOrDefault(i - 1, j - 1)
                + GetValueOrDefault(i + 1, j - 1)
                + GetValueOrDefault(i - 1, j + 1)
                + GetValueOrDefault(i + 1, j + 1);
        }

        int GetValueOrDefault(int i, int j) => grid
            .ElementAtOrDefault(i) ?
            .ElementAtOrDefault(j) ?? 0;
    }

    public int AdjacentSum(int value) => adjacentSumDict[value];

    public int DiagonalSum(int value) => diagonalSumDict[value];
}