public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var dict = new Dictionary<string, bool>();

        foreach (var str in arr)
            dict[str] = !dict.ContainsKey(str);

        foreach (var str in arr)
            if (dict[str] && --k == 0)
                return str;
        
        return string.Empty;
    }
}