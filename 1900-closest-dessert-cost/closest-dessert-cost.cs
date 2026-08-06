public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Search(currentCost: 0, topping: 0);
        return result;

        void Search(int currentCost, int topping)
        {
            foreach (var baseCost in baseCosts)
                CheckCost(currentCost + baseCost);

            if (topping == toppingCosts.Length ||
                currentCost >= target)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                var toppingCost = toppingCosts[i];
                Search(currentCost + 1 * toppingCost, i + 1);
                Search(currentCost + 2 * toppingCost, i + 1);
            }
        }

        void CheckCost(int cost)
        {
            var res = (Math.Abs(result - target), result);
            var cur = (Math.Abs(cost - target), cost);

            if (res.CompareTo(cur) > 0)
                result = cost;
        }
    }
}