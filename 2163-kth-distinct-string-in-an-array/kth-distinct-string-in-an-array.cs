public class Solution
{
    public string KthDistinct(string[] arr, int k) => arr
        .GroupBy(str => str, (key, gr) => (key, gr.Count()))
        .Where(gr => gr.Item2 == 1)
        .ElementAtOrDefault(k - 1).Item1 ?? string.Empty;
}