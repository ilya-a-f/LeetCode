public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var dict = new OrderedDictionary<string, int>(arr.Length);

        foreach (var str in arr)
        {
            dict[str] = dict.GetValueOrDefault(str) + 1;
        }

        foreach (var (str, count) in dict)
        {
            if (count == 1 && --k == 0)
                return str;
        }

        return string.Empty;
    }
}