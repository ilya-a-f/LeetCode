public class Solution
{
    public int LongestPalindrome(string s) =>
        int.Clamp(s.Length + 1 - BitOperations.PopCount(s.Aggregate(0UL, (a, c) => a ^ 1UL << c)), 0, s.Length);
}