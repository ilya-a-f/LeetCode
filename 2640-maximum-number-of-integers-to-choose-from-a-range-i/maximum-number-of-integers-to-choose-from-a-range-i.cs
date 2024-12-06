public class Solution
{
    public int MaxCount(int[] banned, int n, int maxSum) =>
        Enumerable.Range(1, n)
            .Except(banned)
            .TakeWhile(i => (maxSum -= i) >= 0)
            .Count();
}