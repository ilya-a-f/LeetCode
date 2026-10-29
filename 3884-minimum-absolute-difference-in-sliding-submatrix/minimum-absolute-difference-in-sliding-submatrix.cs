public class Solution
{
    public int[][] MinAbsDiff(int[][] grid, int k)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = new int[m - k + 1][];

        for (var i = 0; i < result.Length; i++)
            result[i] = new int[n - k + 1];

        for (var r = 0; r < result.Length; r++)
        for (var c = 0; c < result[0].Length; c++)
            result[r][c] = GetMinAbsDiff(r, c);

        return result;

        int GetMinAbsDiff(int row, int col)
        {
            var index = 0;
            var values = new int[k * k];
            var minDiff = int.MaxValue;
            Array.Fill(values, int.MinValue);

            for (var r = row; r < row + k; r++)
            for (var c = col; c < col + k; c++)
            {
                if (values[index] != grid[r][c])
                    values[index++] = grid[r][c];
            }

            values.AsSpan(..index).Sort();

            for (var i = 1; i < index; i++)
            {
                var diff = values[i] - values[i - 1];
                if (diff != 0)
                    minDiff = Math.Min(diff, minDiff);
            }

            return minDiff == int.MaxValue ? 0 : minDiff;
        }
    }
}