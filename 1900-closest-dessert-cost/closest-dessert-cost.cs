public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Search(cost: 0, topping: 0);
        return result;

        void Search(int cost, int topping)
        {
            foreach (var baseCost in baseCosts)
            {
                var current = baseCost + cost;
                var cur = (Math.Abs(current - target), current);
                var res = (Math.Abs(result - target), result);

                if (res.CompareTo(cur) > 0)
                    result = current;
            }

            if (topping == toppingCosts.Length || cost >= target)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                Search(cost + 1 * toppingCosts[i], i + 1);
                Search(cost + 2 * toppingCosts[i], i + 1);
            }
        }
    }
}