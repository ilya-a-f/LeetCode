public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;

        foreach (var baseCost in baseCosts)
            Search(baseCost, topping: 0);

        return result;

        void Search(int current, int topping)
        {
            var resultDelta = Math.Abs(target - result);
            var currentDelta = Math.Abs(current - target);

            if (currentDelta < resultDelta)
                result = current;

            if (currentDelta == resultDelta)
                result = Math.Min(result, current);

            if (topping == toppingCosts.Length || current > result)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                var toppingCost = toppingCosts[i];
                Search(current + 1 * toppingCost, i + 1);
                Search(current + 2 * toppingCost, i + 1);
            }
        }
    }
}