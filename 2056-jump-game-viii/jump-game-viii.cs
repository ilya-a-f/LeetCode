public class Solution
{
    public long MinCost(int[] nums, int[] costs)
    {
        var n = nums.Length;
        var minCosts = new long[n];
        var stackLE = new Stack<int>();
        var stackGT = new Stack<int>();
        Array.Fill(minCosts, long.MaxValue);
        minCosts[0] = 0;

        for (var j = 0; j < n; j++)
        {
            while (stackLE.TryPeek(out var i) && nums[i] <= nums[j])
            {
                stackLE.Pop();
                var cost = minCosts[i] + costs[j];
                minCosts[j] = Math.Min(cost, minCosts[j]);
            }

            while (stackGT.TryPeek(out var i) && nums[i] > nums[j])
            {
                stackGT.Pop();
                var cost = minCosts[i] + costs[j];
                minCosts[j] = Math.Min(cost, minCosts[j]);
            }

            stackLE.Push(j);
            stackGT.Push(j);
        }

        return minCosts[n - 1];
    }
}