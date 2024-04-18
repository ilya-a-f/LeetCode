public class Solution
{
    public bool CheckValid(int[][] matrix)
    {
        var rows =
            from i in Enumerable.Range(0, matrix.Length)
            select matrix[i];

        var cols =
            from i in Enumerable.Range(0, matrix.Length)
            select from row in matrix select row[i];

        return
            rows.All(row => row.Distinct().Count() == matrix.Length) &&
            cols.All(col => col.Distinct().Count() == matrix.Length);
    }
}