public class Solution
{
    public bool CheckValid(int[][] matrix)
    {
        var n = matrix.Length;
        return matrix.All(row => row.Distinct().Count() == n) &&
            matrix.First().Select((_, i) => matrix.Select(row => row[i])).All(col => col.Distinct().Count() == n);

            // grid.First().Select((_, c) => grid.Max(r => r[c])).Sum();
    }
}