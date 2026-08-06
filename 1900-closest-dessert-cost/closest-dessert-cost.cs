public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Search(topping: 0, toppingsCost: 0);
        return result;

        void Search(int topping, int toppingsCost)
        {
            foreach (var baseCost in baseCosts)
            {
                var current = toppingsCost + baseCost;
                var resDiff = Math.Abs(result - target);
                var curDiff = Math.Abs(current - target);

                if (curDiff == resDiff)
                    result = Math.Min(current, result);

                if (curDiff < resDiff)
                    result = current;
            }

            if (topping == toppingCosts.Length ||
                toppingsCost >= target ||
                result == target)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                Search(i + 1, toppingsCost + 1 * toppingCosts[i]);
                Search(i + 1, toppingsCost + 2 * toppingCosts[i]);
            }
        }
    }
}