public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        var set = new HashSet<int>();
        Generate(toppingsCost: 0, topping: 0);

        foreach (var toppingsCost in set)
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

        return result;

        void Generate(int toppingsCost, int topping)
        {
            set.Add(toppingsCost);

            if (toppingsCost >= target || topping == toppingCosts.Length)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                Generate(toppingsCost + 1 * toppingCosts[i], i + 1);
                Generate(toppingsCost + 2 * toppingCosts[i], i + 1);
            }
        }
    }
}