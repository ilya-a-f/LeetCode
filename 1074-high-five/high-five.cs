public class Solution
{
    public int[][] HighFive(int[][] items) => items
        .GroupBy(item => item[0], item => item[1])
        .Select(scores => new[] { scores.Key, (int)scores.OrderDescending().Take(5).Average() })
        .OrderBy(result => result[0])
        .ToArray();
}