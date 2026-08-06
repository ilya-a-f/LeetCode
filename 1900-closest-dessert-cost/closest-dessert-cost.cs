public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        var maxBase = baseCosts.Max();
        var maxTopping = toppingCosts.Max();
        var max = Math.Max(maxBase, 2 * maxTopping);
        var totalStates = target + max + 1;
        var dp = new bool[totalStates];

        foreach (var baseCost in baseCosts)
            dp[baseCost] = true;

        foreach (var toppingCost in toppingCosts)
        {
            var snapshot = dp.ToArray();

            for (var i = 0; i < snapshot.Length; i++)
            {
                if (snapshot[i] && i + toppingCost < dp.Length)
                    dp[i + toppingCost] = true;

                if (snapshot[i] && i + 2 * toppingCost < dp.Length)
                    dp[i + 2 * toppingCost] = true;
            }
        }

        for (var i = 0; i < dp.Length; i++)
        {
            if (dp[i])
            {
                var curDiff = Math.Abs(i - target);
                var resDiff = Math.Abs(result - target);

                if (curDiff == resDiff)
                    result = Math.Min(i, result);

                if (curDiff < resDiff)
                    result = i;
            }
        }

        return result;
    }
}