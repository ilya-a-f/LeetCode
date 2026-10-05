public class Solution
{
    public long[] MinimumCosts(int[] regular, int[] express, int expressCost)
    {
        var n = regular.Length;
        var result = new long[n];
        long regCostMin = 0, expCostMin = expressCost;

        for (var i = 0; i < n; i++)
        {
            var nextR = Math.Min(expCostMin, regCostMin) + regular[i];
            var nextE = Math.Min(expCostMin, regCostMin + expressCost) + express[i];
            (regCostMin, expCostMin) = (nextR, nextE);
            result[i] = Math.Min(regCostMin, expCostMin);
        }

        return result;
    }
}