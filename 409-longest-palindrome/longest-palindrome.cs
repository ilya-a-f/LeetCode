public class Solution
{
    public int LongestPalindrome(string s)
    {
        var dict = new Dictionary<char, int>();

        foreach (var c in s)
            dict[c] = dict.GetValueOrDefault(c) + 1;

        var pairs = dict.Sum(kv => kv.Value / 2) * 2;
        return pairs + (s.Length > pairs ? 1 : 0);
    }
}