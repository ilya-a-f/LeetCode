public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        var m = toppingCosts.Length;
        var cache = new int[1 << m, 1 << m];

        for (var topping1 = 0; topping1 < 1 << m; topping1++)
        for (var topping2 = 0; topping2 < 1 << m; topping2++)
        {
            if (topping1 != 0)
            {
                var toppingIndex = int.TrailingZeroCount(topping1);
                var toppingNext = topping1 ^ 1 << toppingIndex;
                var cost = cache[toppingNext, topping2];
                cost += toppingCosts[toppingIndex];
                cache[topping1, topping2] = cost;
            }
            else if (topping2 != 0)
            {
                var toppingIndex = int.TrailingZeroCount(topping2);
                var toppingNext = topping2 ^ 1 << toppingIndex;
                var cost = cache[topping1, toppingNext];
                cost += toppingCosts[toppingIndex];
                cache[topping1, topping2] = cost;
            }
        }

        foreach (var baseCost in baseCosts)
        foreach (var toppingsCost in cache)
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