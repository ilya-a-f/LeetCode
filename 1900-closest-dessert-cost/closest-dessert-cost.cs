public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;

        foreach (var baseCost in baseCosts)
            Search(baseCost, topping: 0);

        return result;

        void Search(int currentCost, int topping)
        {
            var curDiff = Math.Abs(currentCost - target);
            var resDiff = Math.Abs(result - target);

            if (curDiff == resDiff)
                result = Math.Min(currentCost, result);

            if (curDiff < resDiff)
                result = currentCost;

            if (topping == toppingCosts.Length ||
                currentCost >= target ||
                result == target)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                Search(currentCost + 1 * toppingCosts[i], i + 1);
                Search(currentCost + 2 * toppingCosts[i], i + 1);
            }
        }
    }
}