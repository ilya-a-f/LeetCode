public class Solution
{
    public int FindLucky(int[] arr) => arr
        .GroupBy(a => a)
        .Where(g => g.Key == g.Count())
        .Select(g => g.Key)
        .DefaultIfEmpty(-1)
        .Max();
}