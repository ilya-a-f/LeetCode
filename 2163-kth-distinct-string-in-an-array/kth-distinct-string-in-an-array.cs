public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var dict = new OrderedDictionary<string, bool>();

        foreach (var str in arr)
            dict[str] = !dict.ContainsKey(str);

        foreach (var (str, distinct) in dict)
            if (distinct && --k == 0)
                return str;

        return string.Empty;
    }
}