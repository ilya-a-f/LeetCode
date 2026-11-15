public class Solution
{
    public int MatrixMedian(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var medianIndex = m * n / 2;

        var lo = int.MaxValue;
        var hi = int.MinValue;

        foreach (var row in grid)
        {
            lo = Math.Min(lo, row[0]);
            hi = Math.Max(hi, row[^1]);
        }

        while (lo < hi)
        {
            var value = lo + (hi - lo) / 2;
            var count = CountLessOrEqual(grid, value);

            if (count <= medianIndex)
                lo = value + 1;
            else
                hi = value;
        }

        return lo;
    }

    public int CountLessOrEqual(int[][] grid, int value)
    {
        int count = 0;

        foreach (var row in grid)
            count += UpperBound(row, value);

        return count;
    }

    public int UpperBound(int[] row, int value)
    {
        var left = 0;
        var right = row.Length;

        while (left < right)
        {
            var index = (left + right) / 2;

            if (row[index] <= value)
                left = index + 1;
            else
                right = index;
        }

        return left;
    }
}