public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Search(toppingsCost: 0, topping: 0);
        return result;

        void Search(int toppingsCost, int topping)
        {
            foreach (var baseCost in baseCosts)
            {
                var current = baseCost + toppingsCost;
                var resDiff = Math.Abs(result - target);
                var curDiff = Math.Abs(current - target);

                if (curDiff == resDiff)
                    result = Math.Min(current, result);

                if (curDiff < resDiff)
                    result = current;
            }

            if (topping == toppingCosts.Length || toppingsCost >= target)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                Search(toppingsCost + 1 * toppingCosts[i], i + 1);
                Search(toppingsCost + 2 * toppingCosts[i], i + 1);
            }
        }
    }
}