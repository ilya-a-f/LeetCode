public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var result = new StringBuilder();
        var dict = new Dictionary<char, int>();

        for (var i = 0; i < s.Length; i++)
        {
            if (!dict.TryGetValue(s[i], out var j) || result.Length - j > k)
            {
                dict[s[i]] = result.Length;
                result.Append(s[i]);
            }
        }

        return result.ToString();
    }
}