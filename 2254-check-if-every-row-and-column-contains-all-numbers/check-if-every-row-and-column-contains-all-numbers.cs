public class Solution
{
    public bool CheckValid(int[][] matrix)
    {
        var rows =
            from i in Enumerable.Range(0, matrix.Length)
            let row = matrix[i]
            select row;

        var cols =
            from i in Enumerable.Range(0, matrix.Length)
            let col = from row in matrix select row[i]
            select col;

        return
            rows.All(row => row.Distinct().Count() == matrix.Length) &&
            cols.All(col => col.Distinct().Count() == matrix.Length);
    }
}