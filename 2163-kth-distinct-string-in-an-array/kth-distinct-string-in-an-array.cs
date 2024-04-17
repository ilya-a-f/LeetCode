public class Solution
{
    public string KthDistinct(string[] arr, int k)
    {
        var dict = new Dictionary<string, bool>();

        foreach (var str in arr)
            dict[str] = !dict.ContainsKey(str);

        return arr.Where(str => dict[str]).Skip(k - 1).FirstOrDefault(string.Empty);        
    }
}