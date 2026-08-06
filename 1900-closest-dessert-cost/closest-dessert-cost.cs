public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Search(current: 0, topping: 0);
        return result;

        void Search(int current, int topping)
        {
            if (topping == toppingCosts.Length || current >= target)
            {
                foreach (var baseCost in baseCosts)
                    CheckCost(current + baseCost);

                return;
            }

            var toppingCost = toppingCosts[topping];
            Search(current + 0 * toppingCost, topping + 1);
            Search(current + 1 * toppingCost, topping + 1);
            Search(current + 2 * toppingCost, topping + 1);
        }

        void CheckCost(int current)
        {
            var resultDelta = Math.Abs(result - target);
            var currentDelta = Math.Abs(current - target);

            if (currentDelta < resultDelta)
                result = current;

            if (currentDelta == resultDelta)
                result = Math.Min(result, current);
        }
    }
}