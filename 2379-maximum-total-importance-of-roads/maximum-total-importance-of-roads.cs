public class Solution
{
    public long MaximumImportance(int n, int[][] roads) => roads
        .SelectMany(road => road)
        .GroupBy(city => city, (_, gr) => gr.Count())
        .OrderDescending()
        .Select((count, i) => 1L * count * (n - i))
        .Sum();
}