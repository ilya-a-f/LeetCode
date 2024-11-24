public class Solution
{
    public long MaxMatrixSum(int[][] matrix)
    {
        var result = 0L;
        var count = 0;
        var min = int.MaxValue;

        foreach (var row in matrix)
        foreach (var elem in row)
        {
            result += Math.Abs(elem);
            count += int.IsNegative(elem) ? 1 : 0;
            min = Math.Min(min, Math.Abs(elem));
        }

        if (int.IsOddInteger(count))
            result -= 2 * min;

        return result;
    }
}