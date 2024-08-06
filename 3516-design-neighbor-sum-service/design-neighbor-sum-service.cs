public class neighborSum
{
    Dictionary<int, int> adjacentSumDict = new();
    Dictionary<int, int> diagonalSumDict = new();

    public neighborSum(int[][] grid)
    {
        for (var i = 0; i < grid.Length; i++)
        for (var j = 0; j < grid.Length; j++)
        {
            var value = grid[i][j];

            adjacentSumDict[value] =
                GetValue(i - 1, j) +
                GetValue(i + 1, j) +
                GetValue(i, j - 1) +
                GetValue(i, j + 1);
            
            diagonalSumDict[value] =
                GetValue(i - 1, j - 1) +
                GetValue(i + 1, j - 1) +
                GetValue(i - 1, j + 1) +
                GetValue(i + 1, j + 1);
        }

        int GetValue(int i, int j) =>
            grid.ElementAtOrDefault(i)?.ElementAtOrDefault(j) ?? 0;
    }

    public int AdjacentSum(int value) => adjacentSumDict[value];
    
    public int DiagonalSum(int value) => diagonalSumDict[value];
}