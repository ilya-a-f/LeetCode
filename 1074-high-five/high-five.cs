public class Solution
{
    public int[][] HighFive(int[][] items) => items
        .OrderBy(item => item[0]).ThenByDescending(item => item[1])
        .GroupBy(item => item[0], item => item[1])
        .Select(scores => new[] { scores.Key, (int)scores.Take(5).Average() })
        .ToArray();
}