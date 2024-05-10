public class Solution
{
    public bool CanMakeSquare(char[][] grid) =>
    (
        from row in Enumerable.Range(0, 2)
        from col in Enumerable.Range(0, 2)
        select
        (
            from i in Enumerable.Range(0, 2)
            from j in Enumerable.Range(0, 2)
            select grid[row + i][col + j]
        )
    ).Any(c => c.Count(e => e == 'B') != 2);
}