public class Solution
{
    public int[][] Construct2DArray(int[] original, int m, int n)
    {
        if (m * n != original.Length)
            return new int[0][];

        var result = Enumerable.Range(0, m)
            .Select(i => new int[n]).ToArray();

        for (var i = 0; i < original.Length; i++)
        {
            var (row, col) = int.DivRem(i, n);
            result[row][col] = original[i];
        }

        return result;
    }
}