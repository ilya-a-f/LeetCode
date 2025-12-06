public class Solution
{
    public int MinOperations(int n)
    {
        var result = 0;

        for (var i = 0; i < n; i++)
            result += Math.Abs(2 * i - n);

        return result / 2;
    }
}