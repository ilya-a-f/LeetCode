public class Solution
{
    public IList<int> ZigzagTraversal(int[][] grid) => grid
        .SelectMany((row, i) => i % 2 == 0 ? row : row.Reverse())
        .Where((num, i) => i % 2 == 0)
        .ToList();
}