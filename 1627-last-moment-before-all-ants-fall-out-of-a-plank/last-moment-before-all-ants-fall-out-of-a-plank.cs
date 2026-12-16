public class Solution
{
    public int GetLastMoment(int n, int[] left, int[] right)
    {
        var result = 0;

        foreach (var i in left)
            result = Math.Max(result, i);

        foreach (var j in right)
            result = Math.Max(result, n - j);

        return result;
    }
}