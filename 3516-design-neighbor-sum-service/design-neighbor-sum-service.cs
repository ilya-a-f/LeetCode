public class neighborSum
{
    private int[] adjacentSums;
    private int[] diagonalSums;

    public neighborSum(int[][] grid)
    {
        var n = grid.Length;

        adjacentSums = new int[n * n];
        diagonalSums = new int[n * n];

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

        int GetValueOrDefault(int i, int j) =>
            i >= 0 && i < n &&
            j >= 0 && j < n ?
            grid[i][j] : 0;
    }

    public int AdjacentSum(int value) => adjacentSums[value];

    public int DiagonalSum(int value) => diagonalSums[value];
}