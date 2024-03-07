public class Solution
{
    public int[][] Transpose(int[][] matrix)
    {
        var getColumn = (int n) => matrix.Select(r => r[n]).ToArray();
        return matrix.First().Select((_, n) => getColumn(n)).ToArray();
    }
}