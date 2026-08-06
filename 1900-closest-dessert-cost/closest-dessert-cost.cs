public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        Array.Sort(toppingCosts, (a, b) => b - a);
        Search(toppingsCost: 0, topping: 0);
        return result;

        void Search(int toppingsCost, int topping)
        {
            foreach (var baseCost in baseCosts)
            {
                var current = baseCost + toppingsCost;
                var cur = (Math.Abs(current - target), current);
                var res = (Math.Abs(result - target), result);

                if (res.CompareTo(cur) > 0)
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