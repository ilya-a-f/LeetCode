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
            result[r][c] = MinAbsDiff(r, c);

        return result;

        int MinAbsDiff(int row, int col)
        {
            var index = 0;
            var values = new int[k * k];
            var minAbsDiff = int.MaxValue;

            for (var r1 = row; r1 < row + k; r1++)
            for (var c1 = col; c1 < col + k; c1++)
                values[index++] = grid[r1][c1];
            
            Array.Sort(values);

            for (var i = 1; i < values.Length; i++)
            {
                var diff = Math.Abs(values[i] - values[i - 1]);
                if (diff != 0)
                    minAbsDiff = Math.Min(diff, minAbsDiff);
            }

            return minAbsDiff == int.MaxValue ? 0 : minAbsDiff;
        }
    }
}