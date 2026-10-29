using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var result = new List<char>(s.Length);
        var chars = new HashSet<char>();

        for (var i = 0; i < s.Length; i++)
        {
            if (chars.Add(s[i]))
                result.Add(s[i]);

            if (chars.Count == k + 1)
                chars.Remove(result[^(k + 1)]);
        }

        return new string(AsSpan(result));
    }
}