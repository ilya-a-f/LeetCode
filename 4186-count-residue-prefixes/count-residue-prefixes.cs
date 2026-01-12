public class Solution
{
    public int ResiduePrefixes(string s)
    {
        var chars = new HashSet<char>();
        return s.Index().Sum(p =>
        {
            chars.Add(p.Item);
            return ((p.Index + 1) % 3 == chars.Count) ? 1 : 0;
        });
    }
}