public class Solution
{
    public int MinDeletionSize(string[] strs)
    {
        var cols =
            from row in Enumerable.Range(1, strs.Length - 1)
            from col in Enumerable.Range(0, strs[0].Length)
            where strs[row-1][col] > strs[row][col]
            select col;

        return cols.Distinct().Count();
    }
}