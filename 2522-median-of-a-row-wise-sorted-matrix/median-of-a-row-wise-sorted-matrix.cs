public class Solution
{
    public int MatrixMedian(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var targetCount = m * n / 2;

        var left = int.MaxValue;
        var right = int.MinValue;

        foreach (var row in grid)
        {
            left = Math.Min(left, row[0]);
            right = Math.Max(right, row[^1]);
        }

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var count = CountLessOrEqual(grid, mid);

            if (count <= targetCount)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }

    public int CountLessOrEqual(int[][] grid, int candidate)
    {
        int count = 0;

        foreach (var row in grid)
            count += UpperBound(row, candidate);

        return count;
    }

    public int UpperBound(int[] row, int target)
    {
        var left = 0;
        var right = row.Length;

        while (left < right)
        {
            var mid = (left + right) / 2;

            if (row[mid] <= target)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}