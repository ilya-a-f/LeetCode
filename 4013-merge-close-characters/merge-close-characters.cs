public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var result = new StringBuilder();
        var last = new Dictionary<char, int>();

        foreach (var c in s)
        {
            if (!last.TryGetValue(c, out var i) || result.Length - i > k)
            {
                last[c] = result.Length;
                result.Append(c);
            }
        }

        return result.ToString();
    }
}