public class Solution
{
    public int DeleteGreatestValue(int[][] grid)
    {
        var sorted = Array.ConvertAll(grid, row =>
            row.OrderDescending().ToArray());

        return Enumerable.Range(0, sorted[0].Length)
            .Sum(i => sorted.Select(row => row[i]).Max());
    }
}