public class Solution
{
    public int[][] HighFive(int[][] items) => items
        .GroupBy(item => item[0], item => item[1])
        .OrderBy(gr => gr.Key)
        .Select(gr => new[] { gr.Key, (int)gr.OrderDescending().Take(5).Average() })
        .ToArray();
}