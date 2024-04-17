public class Solution
{
    public string KthDistinct(string[] arr, int k) => arr
        .GroupBy(a => a)
        .Where(g => g.Count() == 1)
        .ElementAtOrDefault(k - 1)?.Key ?? string.Empty;
}