public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var dict = new OrderedDictionary<string, int>();

        foreach (var str in arr)
        {
            dict.TryAdd(str, 0);
            dict[str] += 1;
        }

        foreach (var (str, count) in dict)
        {
            if (count == 1 && --k == 0)
                return str;
        }

        return string.Empty;
    }
}