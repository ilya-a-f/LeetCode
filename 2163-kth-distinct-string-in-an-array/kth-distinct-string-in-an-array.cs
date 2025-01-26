public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var dict = new OrderedDictionary<string, int>(arr.Length);

        foreach (var str in arr)
        {
            if (dict.TryGetValue(str, out var count))
                dict[str] = count + 1;
            else
                dict[str] = 1;
        }

        foreach (var (str, count) in dict)
        {
            if (count == 1 && --k == 0)
                return str;
        }

        return string.Empty;
    }
}