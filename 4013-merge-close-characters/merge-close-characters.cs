public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var result = new StringBuilder();
        var dict = new Dictionary<char, int>();

        foreach (var c in s)
        {
            if (!dict.TryGetValue(c, out var i) || result.Length - i > k)
            {
                dict[c] = result.Length;
                result.Append(c);
            }
        }

        return result.ToString();
    }
}