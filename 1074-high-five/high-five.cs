public class Solution
{
    public int[][] HighFive(int[][] items) => items
        .OrderBy(item => item[0])
        .ThenByDescending(item => item[1])
        .GroupBy(item => item[0], item => item[1])
        .Select(gr => new[] { gr.Key, (int)gr.Take(5).Average() })
        .ToArray();
}