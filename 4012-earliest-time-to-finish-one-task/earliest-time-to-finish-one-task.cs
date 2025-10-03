public class Solution
{
    public int EarliestTime(int[][] tasks) =>
        tasks.Min(task => task[0] + task[1]);
}