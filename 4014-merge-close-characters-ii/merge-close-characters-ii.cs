public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var chars = new HashSet<char>();
        var result = new StringBuilder(s.Length);

        for (var i = 0; i < s.Length; i++)
        {
            if (chars.Add(s[i]))
                result.Append(s[i]);

            if (chars.Count == k + 1)
                chars.Remove(result[^(k + 1)]);
        }

        return result.ToString();
    }
}