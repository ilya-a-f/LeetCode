public class Solution
{
    public int CountNegatives(int[][] grid)
    {
        var result = 0;

        foreach (var row in grid)
        {
            var index = FindFirstNegative(row, 0);
            result += row.Length - index;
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