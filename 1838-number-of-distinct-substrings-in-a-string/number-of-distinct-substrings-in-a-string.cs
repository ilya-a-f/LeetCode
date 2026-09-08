public class Solution
{
    public int CountDistinct(string s)
    {
        var distinct = new HashSet<string>();

        for (var i = 0; i < s.Length; i++)
        for (var j = i + 1; j <= s.Length; j++)
        {
            var substring = s[i..j];
            distinct.Add(substring);
        }

        return distinct.Count;
    }
}