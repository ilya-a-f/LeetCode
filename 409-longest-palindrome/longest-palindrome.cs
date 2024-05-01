public class Solution
{
    public int LongestPalindrome(string s)
    {
        var pairs = s.GroupBy(c => c, (_, gr) => gr.Count() / 2).Sum();
        return pairs * 2 + (s.Length > pairs * 2 ? 1 : 0);
    }
}