public class Solution
{
    public long MinCost(int[] nums, int[] costs)
    {
        var n = nums.Length;
        var minCosts = new long[n];
        var stack1 = new Stack<int>();
        var stack2 = new Stack<int>();
        Array.Fill(minCosts, long.MaxValue);
        minCosts[0] = 0;

        for (var j = 0; j < n; j++)
        {
            while (stack1.TryPeek(out var i) && nums[i] <= nums[j])
            {
                stack1.Pop();
                var cost = minCosts[i] + costs[j];
                minCosts[j] = Math.Min(minCosts[j], cost);
            }

            while (stack2.TryPeek(out var i) && nums[i] > nums[j])
            {
                stack2.Pop();
                var cost = minCosts[i] + costs[j];
                minCosts[j] = Math.Min(minCosts[j], cost);
            }

            stack1.Push(j);
            stack2.Push(j);
        }

        return minCosts[n - 1];
    }
}