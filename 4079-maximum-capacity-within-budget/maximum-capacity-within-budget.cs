public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        var result = 0;
        var n = costs.Length;
        var prefix = new int[n];
        Array.Sort(costs, capacity);

        // adding two virtual machines for
        // pairing them with current machine
        // to take into account edge cases:
        // "unaffordable machine" - int.MinValue
        // "select single machine" - 0

        costs    = [int.MinValue, 0, ..costs];
        prefix   = [int.MinValue, 0, ..prefix];
        capacity = [int.MinValue, 0, ..capacity];

        for (int i = 2; i < costs.Length; i++)
        {
            var j = LowerBound(costs, i, budget - costs[i]) - 1;
            result = Math.Max(result, capacity[i] + prefix[j]);
            prefix[i] = Math.Max(capacity[i], prefix[i - 1]);
        }

        return result;

        static int LowerBound(int[] arr, int right, int target)
        {
            var left = 0;

            while (left < right)
            {
                var mid = (left + right) / 2;

                if (arr[mid] < target)
                    left = mid + 1;
                else
                    right = mid;
            }

            return left;
        }
    }
}