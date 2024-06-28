public class Solution
{
    public long MaximumImportance(int n, int[][] roads) => roads
        .SelectMany(road => road)
        .GroupBy(city => city, (_, gr) => gr.Count())
        .OrderDescending()
        .Zip(Enumerable.Range(1, n).Reverse())
        .Sum(p => 1L * p.First * p.Second);
}