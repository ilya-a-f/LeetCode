public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var result = new List<char>();
        var chars = new HashSet<char>();

        for (int i = 0; i < s.Length; i++)
        {
            if (chars.Add(s[i]))
                result.Add(s[i]);

            if (chars.Count > k)
                chars.Remove(result[^(k + 1)]);
        }

        return string.Concat(result);
    }
}