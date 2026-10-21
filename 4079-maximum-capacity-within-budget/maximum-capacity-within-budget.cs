public class Solution
{
    public int MaxCapacity(int[] costs, int[] capacity, int budget)
    {
        var result = 0;
        var n = costs.Length;
        var maximum = new int[n];
        Array.Sort(costs, capacity);

        // adding two virtual machines for
        // pairing them with current machine
        // to take into account edge cases:
        // "unaffordable machine" - int.MinValue
        // "select single machine" - 0

        costs    = [int.MinValue, 0, ..costs];
        maximum  = [int.MinValue, 0, ..maximum];
        capacity = [int.MinValue, 0, ..capacity];

        for (int i = 2; i < costs.Length; i++)
        {
            var j = BinarySearch(costs, i, budget - costs[i]) - 1;
            result = Math.Max(result, capacity[i] + maximum[j]);
            maximum[i] = Math.Max(capacity[i], maximum[i - 1]);
        }

        return result;

        static int BinarySearch(int[] arr, int right, int target)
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