public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Search(current: 0, topping: 0);
        return result;

        void Search(int current, int topping)
        {
            foreach (var baseCost in baseCosts)
                CheckCost(current + baseCost);

            if (topping == toppingCosts.Length || current >= target)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                var toppingCost = toppingCosts[i];
                Search(current + 1 * toppingCost, i + 1);
                Search(current + 2 * toppingCost, i + 1);
            }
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