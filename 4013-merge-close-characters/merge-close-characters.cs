public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var result = new StringBuilder();
        var dict = new Dictionary<char, int>();
        var delta = 0;

        for (var i = 0; i < s.Length; i++)
        {
            if (dict.TryGetValue(s[i], out var j) && i - j <= k + delta)
            {
                delta += 1;                
            }
            else
            {
                dict[s[i]] = result.Length;
                result.Append(s[i]);
            }
        }

        return result.ToString();        
    }
}