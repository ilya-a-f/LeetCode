public class Solution
{
    public int LongestPalindrome(string s)
    {
        var pairs = s.GroupBy(c => c).Sum(g => g.Count() / 2);
        return pairs * 2 + (s.Length > pairs * 2 ? 1 : 0);
    }
}