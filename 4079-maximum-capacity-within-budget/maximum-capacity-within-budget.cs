public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        var result = 0;
        var n = costs.Length;
        Array.Sort(costs, capacity);

        var maxCapF = new int[n]; // first best
        var maxCapS = new int[n]; // second best
        maxCapF[0] = capacity[0];

        for (var i = 0; i < costs.Length; i++)
        {
            if (costs[i] < budget)
                result = Math.Max(capacity[i], result);

            if (i > 0)
            {
                var minCap = Math.Min(maxCapF[i - 1], capacity[i]);
                maxCapS[i] = Math.Max(maxCapS[i - 1], minCap);
                maxCapF[i] = Math.Max(maxCapF[i - 1], capacity[i]);
            }
        }

        var left = 0;
        var right = n - 1;

        while (left < right)
        {
            if (costs[left] + costs[right] < budget)
            {
                var maxCapLeft = Math.Min(maxCapF[left], maxCapS[right]);
                result = Math.Max(result, maxCapLeft + maxCapF[right]);
                left += 1;
            }
            else
            {
                right -= 1;
            }
        }

        return result;
    }
}