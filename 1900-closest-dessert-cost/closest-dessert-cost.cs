public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = baseCosts.Max();

        foreach (var toppingCost in toppingCosts)
            result += 2 * toppingCost;

        foreach (var baseCost in baseCosts)
            Search(baseCost, topping: 0);

        return result;

        void Search(int cost, int topping)
        {
            var currentDelta = Math.Abs(cost - target);
            var resultDelta = Math.Abs(target - result);

            if (currentDelta < resultDelta)
                result = cost;
            else if (currentDelta == resultDelta)
                result = Math.Min(result, cost);

            if (topping == toppingCosts.Length)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                var toppingCost = toppingCosts[i];
                Search(cost + 1 * toppingCost, i + 1);
                Search(cost + 2 * toppingCost, i + 1);
            }
        }
    }
}