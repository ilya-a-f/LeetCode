public class Solution
{
    public int ResiduePrefixes(string s)
    {
        var chars = new HashSet<char>();
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            chars.Add(s[i]);

            if ((i + 1) % 3 == chars.Count)
                result += 1;
        }

        return result;
    }
}