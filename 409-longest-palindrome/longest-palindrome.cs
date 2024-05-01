public class Solution
{
    public int LongestPalindrome(string s) =>
        Math.Min(s.Length, 1 + s.GroupBy(c => c).Sum(g => g.Count() & -2));
}