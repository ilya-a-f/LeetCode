public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var unique = new Dictionary<string, bool>();
        Array.ForEach(arr, str => unique[str] = !unique.ContainsKey(str));
        return arr.Where(str => unique[str]).ElementAtOrDefault(k - 1) ?? string.Empty;
    }
}