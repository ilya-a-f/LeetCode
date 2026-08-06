public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Search(toppingsCost: 0, topping: 0);
        return result;

        bool Search(int toppingsCost, int topping)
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

                if (curDiff == 0)
                    return true;
            }

            if (topping == toppingCosts.Length || toppingsCost >= target)
                return false;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                if (Search(toppingsCost + 1 * toppingCosts[i], i + 1) ||
                    Search(toppingsCost + 2 * toppingCosts[i], i + 1))
                    return true;
            }

            return false;
        }
    }
}