public class Solution
{
    public int SumOfGoodIntegers(int n, int k)
    {
        var result = 0;
        var init = Math.Max(1, n - k);

        for (var x = init; x <= n + k; x++)
            result += (n & x) == 0 ? x : 0;

        return result;
    }
}