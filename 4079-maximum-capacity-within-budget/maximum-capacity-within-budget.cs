public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        var result = 0;
        var n = costs.Length;
        var prefix = new int[n];
        Array.Sort(costs, capacity);

        for (var i = 0; i < n; i++)
        {
            prefix[i] = capacity[i];

            if (i > 0 && prefix[i] < prefix[i - 1])
                prefix[i] = prefix[i - 1];

            if (costs[i] < budget)
                result = Math.Max(result, capacity[i]);
        }

        for (int i = 0, j = n - 1; i < n; i++)
        {
            while (j >= 0 && costs[i] + costs[j] >= budget)
                j -= 1;

            var k = Math.Min(j, i - 1);
            var maxCapacity = k >= 0 ? prefix[k] : int.MinValue;
            result = Math.Max(result, capacity[i] + maxCapacity);
        }

        return result;
    }
}