public class Solution
{
    public long[] MinimumCosts(int[] regular, int[] express, int expressCost)
    {
        var n = regular.Length;
        var result = new long[n];
        var expressCosts = new long[n + 1];
        var regularCosts = new long[n + 1];
        Array.Fill(expressCosts, long.MaxValue);
        Array.Fill(regularCosts, long.MaxValue);
        expressCosts[0] = expressCost;
        regularCosts[0] = 0;

        for (var i = 1; i <= n; i++)
        {
            var r1 = regularCosts[i - 1] + regular[i - 1];
            var r2 = expressCosts[i - 1] + regular[i - 1];
            regularCosts[i] = Math.Min(r1, r2);

            var e1 = expressCosts[i - 1] + express[i - 1];
            var e2 = regularCosts[i - 1] + express[i - 1] + expressCost;
            expressCosts[i] = Math.Min(e1, e2);

            result[i - 1] = Math.Min(regularCosts[i], expressCosts[i]);
        }

        return result;
    }
}