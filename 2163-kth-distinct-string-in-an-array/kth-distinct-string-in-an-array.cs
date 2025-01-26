public class Solution
{
    public string KthDistinct(string[] arr, int k) => arr
        .GroupBy(str => str)
        .Where(gr => gr.Count() == 1)
        .ElementAtOrDefault(k - 1)?.Key ?? string.Empty;
}