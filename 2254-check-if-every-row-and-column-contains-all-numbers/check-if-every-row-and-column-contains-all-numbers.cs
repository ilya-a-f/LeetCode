public class Solution
{
    public bool CheckValid(int[][] matrix)
    {
        var rows = matrix;
        var cols = Enumerable.Range(0, matrix.Length)
            .Select(i => matrix.Select(row => row[i]));

        return rows.Concat(cols).All(elems =>
            elems.Distinct().Count() == matrix.Length);
    }
}