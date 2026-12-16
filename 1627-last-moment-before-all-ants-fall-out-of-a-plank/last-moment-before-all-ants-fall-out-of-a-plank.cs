public class Solution
{
    public int GetLastMoment(int n, int[] left, int[] right)
    {
        var result = 0;

        foreach (var l in left)
            result = Math.Max(result, l);

        foreach (var r in right)
            result = Math.Max(result, n - r);

        return result;
    }
}