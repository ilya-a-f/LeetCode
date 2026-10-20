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

        for (int left = 0, right = n - 1; left < n; left++)
        {
            while (right >= 0 && costs[left] + costs[right] >= budget)
                right -= 1;

            var j = Math.Min(right, left - 1);
            var maxCapacity = j >= 0 ? prefix[j] : int.MinValue;
            result = Math.Max(result, capacity[left] + maxCapacity);
        }

        return result;
    }
}