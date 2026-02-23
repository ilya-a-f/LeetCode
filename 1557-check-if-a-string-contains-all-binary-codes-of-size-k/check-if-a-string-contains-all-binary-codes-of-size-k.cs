public class Solution
{
    public bool HasAllCodes(string s, int k)
    {
        var set = new HashSet<string>();

        for (var i = 0; i <= s.Length - k; i++)
        {
            var substring = s.Substring(i, k);
            set.Add(substring);
        }

        return set.Count == 1 << k;
    }
}