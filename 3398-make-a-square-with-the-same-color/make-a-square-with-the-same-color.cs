public class Solution
{
    public bool CanMakeSquare(char[][] grid) =>
    (
        from row in Enumerable.Range(0, 2)
        from col in Enumerable.Range(0, 2)
        let elems =
            from i in Enumerable.Range(0, 2)
            from j in Enumerable.Range(0, 2)
            select grid[row + i][col + j]
        select elems.Count(e => e == 'B')
    ).Any(c => c != 2);
}