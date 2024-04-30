public class Solution
{
    public int DeleteGreatestValue(int[][] grid)
    {
        var sorted = Array.ConvertAll(grid, row =>
            row.OrderDescending().ToList());

        return Enumerable.Range(0, sorted[0].Count)
            .Sum(i => sorted.Select(row => row[i]).Max());
    }
}