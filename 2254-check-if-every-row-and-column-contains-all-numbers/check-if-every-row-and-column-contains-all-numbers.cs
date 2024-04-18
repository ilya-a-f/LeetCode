public class Solution
{
    public bool CheckValid(int[][] matrix)
    {
        var rows = matrix.Select(row => row);
        var cols = Enumerable.Range(0, matrix.Length)
            .Select(i => matrix.Select(row => row[i]));

        return
            rows.All(row => row.Distinct().Count() == matrix.Length) &&
            cols.All(col => col.Distinct().Count() == matrix.Length);
    }
}