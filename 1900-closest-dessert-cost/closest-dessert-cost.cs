using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int ClosestCost(int[] baseCosts, int[] toppingCosts, int target)
    {
        var result = int.MaxValue;

        // Precompute all distinct achievable topping sums ONCE (deduped) instead of
        // recomputing the same 3^m topping-combination tree for every base cost.
        var toppingSums = new HashSet<int> { 0 };
        foreach (var toppingCost in toppingCosts)
        {
            var next = new HashSet<int>();
            foreach (var sum in toppingSums)
            {
                next.Add(sum);                    // 0 units of this topping
                next.Add(sum + toppingCost);       // 1 unit of this topping
                next.Add(sum + 2 * toppingCost);   // 2 units of this topping
            }
            toppingSums = next;
        }

        // Sort once so each base cost can binary-search its closest sum in O(log k)
        var sortedSums = toppingSums.ToList();
        sortedSums.Sort();

        foreach (var baseCost in baseCosts)
        {
            foreach (var sum in ClosestSums(sortedSums, target - baseCost))
            {
                var current = baseCost + sum;
                var resultDelta = Math.Abs(result - target);
                var currentDelta = Math.Abs(current - target);

                if (currentDelta < resultDelta)
                    result = current;

                if (currentDelta == resultDelta)
                    result = Math.Min(result, current);
            }
        }

        return result;

        // Binary search replaces exhaustive 3^m recursion: only the 1-2 nearest
        // sums to `value` can ever produce the closest total, no need to check all of them.
        static IEnumerable<int> ClosestSums(List<int> sums, int value)
        {
            var index = sums.BinarySearch(value);
            if (index >= 0)
            {
                yield return sums[index];
                yield break;
            }

            index = ~index; // insertion point
            if (index < sums.Count)
                yield return sums[index];
            if (index > 0)
                yield return sums[index - 1];
        }
    }
}