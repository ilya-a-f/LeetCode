public class Solution
{
    public string KthDistinct(string[] arr, int k) => arr
        .GroupBy(str => str)
        .Where(gr => gr.Count() == 1)
        .Select(gr => gr.Key)
        .ElementAtOrDefault(k - 1) ?? string.Empty;
}