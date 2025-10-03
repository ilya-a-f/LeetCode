public class Solution
{
    public int EarliestTime(int[][] tasks) =>
        tasks.Min(Enumerable.Sum);
}