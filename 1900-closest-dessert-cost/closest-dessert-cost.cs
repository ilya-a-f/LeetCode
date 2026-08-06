public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        var m = toppingCosts.Length;
        var totalStates = (1 << m) * (1 << m);
        Console.WriteLine(totalStates);
        var dp = new int[totalStates];

        for (var topping = 1; topping < totalStates; topping++)
        {
            var toppingIndex = int.TrailingZeroCount(topping);
            var toppingNext = topping ^ 1 << toppingIndex;
            var cost = dp[toppingNext];
            cost += toppingCosts[toppingIndex % m];
            dp[topping] = cost;
        }

        foreach (var baseCost in baseCosts)
        foreach (var toppingsCost in dp)
        {
            var current = baseCost + toppingsCost;
            var resDiff = Math.Abs(result - target);
            var curDiff = Math.Abs(current - target);

            if (curDiff == resDiff)
                result = Math.Min(current, result);

            if (curDiff < resDiff)
                result = current;
        }

        return result;
    }
}