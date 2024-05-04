public class Solution
{
    public string FirstPalindrome(string[] words) =>
        words.FirstOrDefault(w => w == string.Concat(w.Reverse())) ?? string.Empty;
}