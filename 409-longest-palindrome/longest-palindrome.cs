public class Solution
{
    public int LongestPalindrome(string s) =>
        Math.Min(s.Length, s.GroupBy(c => c).Sum(g => g.Count() & -2) + 1);
}