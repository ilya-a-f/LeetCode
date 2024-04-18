public class Solution
{
    public bool CheckValid(int[][] matrix)
    {
        var rows = matrix.Select(row => row);

        var cols = Enumerable.Range(0, matrix.Length)
            .Select(i => matrix.Select(row => row[i]));

        return rows.Concat(cols).All(nums => nums.Distinct().Count() == matrix.Length);
    }
}