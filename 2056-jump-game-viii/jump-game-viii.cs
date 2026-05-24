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
            Process(stackLE, j, static (num1, num2) => num1 <= num2);
            Process(stackGT, j, static (num1, num2) => num1  > num2);
        }

        return minCosts[n - 1];

        void Process(Stack<int> stack, int j, Func<int, int, bool> cond)
        {
            while (stack.TryPeek(out var i) && cond(nums[i], nums[j]))
            {
                stack.Pop();
                var cost = minCosts[i] + costs[j];
                minCosts[j] = Math.Min(cost, minCosts[j]);
            }

            stack.Push(j);
        }
    }
}