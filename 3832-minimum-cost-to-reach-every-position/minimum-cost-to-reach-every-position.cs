public class Solution
{
    public int[] MinCosts(int[] cost, int min = int.MaxValue) =>
        Array.ConvertAll(cost, c => min = Math.Min(min, c));
}