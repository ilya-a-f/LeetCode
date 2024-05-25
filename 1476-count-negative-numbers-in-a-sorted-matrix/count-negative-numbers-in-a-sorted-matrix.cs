public class Solution
{
    public int CountNegatives(int[][] grid)
    {
        var index = 0;
        var result = 0;

        for (var i = grid.Length - 1; i >= 0; i--)
        {
            index = FindFirstNegative(grid[i], index);
            result += grid[i].Length - index;
        }

        return result;
    }

    public int FindFirstNegative(int[] row, int from)
    {
        var left = from;
        var right = row.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (row[mid] >= 0)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}