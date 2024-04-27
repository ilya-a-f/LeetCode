public class Solution
{
    public string MakeSmallestPalindrome(string s) =>
        string.Concat(s.Reverse().Zip(s).Select(p => (char)Math.Min(p.Item1, p.Item2)));
}