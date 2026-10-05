public class Solution
{
    public long[] MinimumCosts(int[] regular, int[] express, int expressCost)
    {
        var n = regular.Length;
        var result = new long[n];

        long regularCurr = 0;
        long expressCurr = expressCost;

        for (var i = 0; i < n; i++)
        {
            var regularPrev = Math.Min(expressCurr, regularCurr);
            var expressPrev = Math.Min(expressCurr, regularCurr + expressCost);

            regularCurr = regularPrev + regular[i];
            expressCurr = expressPrev + express[i];

            result[i] = Math.Min(regularCurr, expressCurr);
        }

        return result;
    }
}