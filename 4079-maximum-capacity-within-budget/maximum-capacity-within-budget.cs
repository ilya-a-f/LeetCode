public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        var result = 0;
        var n = costs.Length;
        Array.Sort(costs, capacity);
        var prefix = new List<int>();

        for (int i = 0; i < n; i++)
        {
            if (costs[i] < budget)
                result = Math.Max(result, capacity[i]);

            var j = LowerBound(costs, i, budget - costs[i]);
            if (j > 0)
                result = Math.Max(result, capacity[i] + prefix[j - 1]);

            var prev = prefix.ElementAtOrDefault(^1);
            prefix.Add(Math.Max(capacity[i], prev));
        }

        return result;

        int LowerBound(int[] arr, int right, int target)
        {
            var left = 0;

            while (left < right)
            {
                var mid = left + (right - left) / 2;

                if (arr[mid] >= target)
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }
    }
}