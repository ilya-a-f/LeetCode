public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var dict = new OrderedDictionary<string, bool>(arr.Length);

        foreach (var str in arr)
        {
            dict[str] = !dict.ContainsKey(str);
        }

        foreach (var (str, unique) in dict)
        {
            if (unique && --k == 0)
                return str;
        }

        return string.Empty;
    }
}