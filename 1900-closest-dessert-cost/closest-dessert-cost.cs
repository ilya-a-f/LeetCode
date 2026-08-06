public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;
        var set = new HashSet<int>();
        Generate(topping: 0, toppingsCost: 0);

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

            if (result == target)
                break;
        }

        return result;

        void Generate(int topping, int toppingsCost)
        {
            set.Add(toppingsCost);

            if (topping == toppingCosts.Length ||
                toppingsCost >= target)
                return;

            for (var i = topping; i < toppingCosts.Length; i++)
            {
                Generate(i + 1, toppingsCost + 1 * toppingCosts[i]);
                Generate(i + 1, toppingsCost + 2 * toppingCosts[i]);
            }
        }
    }
}