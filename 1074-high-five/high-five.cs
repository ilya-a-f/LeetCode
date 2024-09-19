public class Solution
{
    public int[][] HighFive(int[][] items) => items
        .GroupBy(item => item[0])
        .OrderBy(gr => gr.Key)
        .Select(gr => new[] { gr.Key, (int)gr.Select(i => i[1]).OrderDescending().Take(5).Average() })
        .ToArray();
}