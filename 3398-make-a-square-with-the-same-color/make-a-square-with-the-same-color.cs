public class Solution
{
    public bool CanMakeSquare(char[][] grid) =>
    (
        from row in Enumerable.Range(0, 2)
        from col in Enumerable.Range(0, 2)
        select
            from i in Enumerable.Range(0, 2)
            from j in Enumerable.Range(0, 2)
            select grid[row + i][col + j]
    ).Any(square => 2 != square.Count(cell => cell == 'B'));
}