public class Solution
{
    public int LongestPalindrome(string s) =>
        Math.Min(s.Length, s.Length + 1 - BitOperations.PopCount(s.Aggregate(0UL, (a, c) => a ^ 1UL << c)));
}