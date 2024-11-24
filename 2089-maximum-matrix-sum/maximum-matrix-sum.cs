public class Solution
{
    public long MaxMatrixSum(int[][] matrix)
    {
        var neg = 0;
        var res = 0L;
        var min = int.MaxValue;

        foreach (var row in matrix)
        foreach (var num in row)
        {
            res += Math.Abs(num);
            neg += int.IsNegative(num) ? 1 : 0;
            min = Math.Min(min, Math.Abs(num));
        }

        if (int.IsOddInteger(neg))
            res -= 2 * min;

        return res;
    }
}