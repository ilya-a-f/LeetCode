public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var n = s.Length;
        var result = new StringBuilder();
        var dict = new Dictionary<char, int>();

        foreach (var c in s)
        {
            var i = dict.GetValueOrDefault(c, -n-1);
            if (result.Length - i > k)
            {
                dict[c] = result.Length;
                result.Append(c);
            }
        }

        return result.ToString();
    }
}