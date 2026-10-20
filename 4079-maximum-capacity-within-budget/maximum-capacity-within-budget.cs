public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        Array.Sort(costs, capacity);

        var n = costs.Length;
        var right = n - 1;
        var left = 0;

        var result = 0;
        var maxCap1 = new int[n];
        var maxCap2 = new int[n];
        var m1 = 0;
        var m2 = 0;

        for (var i = 0; i < costs.Length; i++)
        {
            if (costs[i] < budget)
                result = Math.Max(capacity[i], result);
        
            m2 = maxCap2[i] = Math.Max(m2, Math.Min(m1, capacity[i]));
            m1 = maxCap1[i] = Math.Max(m1, capacity[i]);
        }

        while (left < right)
        {
            if (costs[left] + costs[right] >= budget)
            {
                right -= 1;
            }
            else
            {
                var maxCapR = maxCap1[right];
                var maxCapL = Math.Min(maxCap1[left], maxCap2[right]);
                result = Math.Max(maxCapL + maxCapR, result);
                left += 1;
            }
        }

        return result;
    }
}