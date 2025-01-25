public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var strings = new Dictionary<string, bool>();

        foreach (var str in arr)
            strings[str] = !strings.ContainsKey(str);

        foreach (var str in arr)
            if (strings[str] && --k == 0)
                return str;

        return string.Empty;
    }
}