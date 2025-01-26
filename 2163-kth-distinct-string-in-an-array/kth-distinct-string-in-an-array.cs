public class Solution
{
    public string KthDistinct(string[] arr, int k) => arr
        .GroupBy(str => str, _ => 0)
        .Where(gr => gr.Count() == 1)
        .ElementAtOrDefault(k - 1)?.Key ?? string.Empty;
}