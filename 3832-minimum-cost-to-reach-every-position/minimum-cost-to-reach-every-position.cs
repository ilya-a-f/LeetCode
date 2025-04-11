public class Solution
{
    public int[] MinCosts(int[] cost, int curr = int.MaxValue) =>
        Array.ConvertAll(cost, c => curr = Math.Min(curr, c));
}