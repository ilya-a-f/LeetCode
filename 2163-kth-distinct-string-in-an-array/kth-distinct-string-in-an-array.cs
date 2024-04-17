public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var unique = new Dictionary<string, bool>();

        foreach (var str in arr)
            unique[str] = !unique.ContainsKey(str);

        foreach (var str in arr)
            if (unique[str] && --k == 0)
                return str;

        return string.Empty;
    }
}