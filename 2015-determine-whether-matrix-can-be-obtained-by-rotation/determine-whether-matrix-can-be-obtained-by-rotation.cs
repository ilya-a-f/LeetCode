public class Solution
{
    public bool FindRotation(int[][] mat, int[][] target)
    {
        return
            mat.Rotate0().SequenceEqual(target.Rotate0()) ||
            mat.Rotate1().SequenceEqual(target.Rotate0()) ||
            mat.Rotate2().SequenceEqual(target.Rotate0()) ||
            mat.Rotate3().SequenceEqual(target.Rotate0());
    }
}

public static class Extensions
{
    public static IEnumerable<int> Rotate0(this int[][] mat)
    {
        var n = mat.Length;
        for (var row = 0; row <= n - 1; row++)
        for (var col = 0; col <= n - 1; col++)
            yield return mat[row][col];
    }

    public static IEnumerable<int> Rotate1(this int[][] mat)
    {
        var n = mat.Length;
        for (var col = 0; col <= n - 1; col++)
        for (var row = n - 1; row >= 0; row--)
            yield return mat[row][col];
    }

    public static IEnumerable<int> Rotate2(this int[][] mat)
    {
        var n = mat.Length;
        for (var row = n - 1; row >= 0; row--)
        for (var col = n - 1; col >= 0; col--)
            yield return mat[row][col];
    }

    public static IEnumerable<int> Rotate3(this int[][] mat)
    {
        var n = mat.Length;
        for (var col = n - 1; col >= 0; col--)
        for (var row = 0; row <= n - 1; row++)
            yield return mat[row][col];
    }
}