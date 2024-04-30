public class Solution
{
    public int DeleteGreatestValue(int[][] grid)
    {
        foreach (var row in grid)
            Array.Sort(row, (a, b) => b.CompareTo(a));

        return Enumerable.Range(0, grid[0].Length)
            .Sum(i => grid.Select(row => row[i]).Max());
    }
}