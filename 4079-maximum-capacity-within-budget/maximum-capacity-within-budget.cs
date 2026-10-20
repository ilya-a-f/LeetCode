public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        Array.Sort(costs, capacity);

        var left = 0;
        var right = costs.Length - 1;

        var result = 0;
        var maxCapacities = new int[costs.Length, 2];
        var m0 = 0;
        var m1 = 0;

        for (var i = 0; i < costs.Length; i++)
        {
            if (costs[i] < budget)
                result = Math.Max(capacity[i], result);
        
            m0 = maxCapacities[i, 0] = Math.Max(m0, Math.Min(m1, capacity[i]));
            m1 = maxCapacities[i, 1] = Math.Max(m1, capacity[i]);
        }

        // for (var i = 0; i < costs.Length; i++)
        // {
        //     Console.WriteLine($"i={i} cost={costs[i]} cap={capacity[i]} 0={maxCapacities[i, 0]} 1={maxCapacities[i, 1]}");
        // }

        while (left < right)
        {
            if (costs[left] + costs[right] >= budget)
            {
                right -= 1;
            }
            else
            {
                if (costs[left] + costs[right] < budget)
                {
                    var mR = maxCapacities[right, 1];
                    var mL = maxCapacities[left, 1];
                    if (mL == mR)
                        mL = Math.Min(mL, maxCapacities[right, 0]);

                    result = Math.Max(mL + mR, result);
                }

                left += 1;
            }
        }

        return result;
    }
}