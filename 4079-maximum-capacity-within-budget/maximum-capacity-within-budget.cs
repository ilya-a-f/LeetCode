public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        var result = 0;
        var n = costs.Length;
        Array.Sort(costs, capacity);

        var maxCapF = new int[n]; // first best in prefix
        var maxCapS = new int[n]; // second best in prefix
        maxCapF[0] = capacity[0];

        // select one machine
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

        // select two machines
        for (int left = 0, right = n - 1; left < right;)
        {
            if (costs[left] + costs[right] < budget)
            {
                var maxCapLeft = Math.Min(maxCapF[left], maxCapS[right]);
                result = Math.Max(result, maxCapLeft  +  maxCapF[right]);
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