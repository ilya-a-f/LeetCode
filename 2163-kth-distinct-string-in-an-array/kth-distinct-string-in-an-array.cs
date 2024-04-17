public class Solution
{
    public string KthDistinct(string[] arr, int k) => arr
        .GroupBy(a => a)
        .Where(g => g.Count() == 1)
        .Select(g => g.Key)
        .Skip(k - 1)
        .FirstOrDefault(string.Empty);
}