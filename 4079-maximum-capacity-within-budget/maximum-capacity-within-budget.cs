public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        var result = 0;
        var n = costs.Length;
        costs = [int.MinValue, 0, ..costs];
        capacity = [int.MinValue, 0, ..capacity];
        var prefix = new int[n + 2];
        prefix[0] = int.MinValue;
        Array.Sort(costs, capacity);

        for (int i = 2; i < costs.Length; i++)
        {
            var j = LowerBound(costs, i, budget - costs[i]);
            result = Math.Max(result, capacity[i] + prefix[j - 1]);
            prefix[i] = Math.Max(capacity[i], prefix[i - 1]);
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