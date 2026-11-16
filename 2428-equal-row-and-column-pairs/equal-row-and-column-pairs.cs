public class Solution
{
    public int EqualPairs(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var counter = grid.CountBy(RowHashCode).ToDictionary();

        for (var col = 0; col < n; col++)
        {
            var hashCode = ColHashCode(col);
            result += counter.GetValueOrDefault(hashCode);
        }

        return result;

        int RowHashCode(int[] row)
        {
            var hashCode = new HashCode();

            for (var i = 0; i < n; i++)
                hashCode.Add(row[i]);

            return hashCode.ToHashCode();
        }

        int ColHashCode(int col)
        {
            var hashCode = new HashCode();

            for (var i = 0; i < n; i++)
                hashCode.Add(grid[i][col]);

            return hashCode.ToHashCode();
        }
    }
}