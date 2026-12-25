public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var shift = 0;
        var result = new StringBuilder();
        var dict = new Dictionary<char, int>();

        for (var i = 0; i < s.Length; i++)
        {
            if (!dict.TryGetValue(s[i], out var j) || i - j - shift > k)
            {
                dict[s[i]] = result.Length;
                result.Append(s[i]);
            }
            else
            {
                shift += 1;
            }
        }

        return result.ToString();
    }
}