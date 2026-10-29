public class Solution
{
    public int[][] MinAbsDiff(int[][] grid, int k)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var resultRows = m - k + 1;
        var resultCols = n - k + 1;
        var result = new int[resultRows][];

        for (var r = 0; r < resultRows; r++)
        for (var c = 0; c < resultCols; c++)
        {
            result[r] ??= new int[resultCols];
            result[r][c] = GetMinAbsDiff(r, c);
        }

        return result;

        int GetMinAbsDiff(int row, int col)
        {
            var index = 0;
            var values = new int[k * k];
            var minDiff = int.MaxValue;

            for (var r = row; r < row + k; r++)
            for (var c = col; c < col + k; c++)
                values[index++] = grid[r][c];

            Array.Sort(values);

            for (var i = 1; i < values.Length; i++)
            {
                var diff = values[i] - values[i - 1];
                if (diff != 0)
                    minDiff = Math.Min(diff, minDiff);
            }

            return minDiff == int.MaxValue ? 0 : minDiff;
        }
    }
}