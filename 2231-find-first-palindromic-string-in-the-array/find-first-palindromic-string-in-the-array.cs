public class Solution
{
    public string FirstPalindrome(string[] words) =>
        words.FirstOrDefault(w => w.Reverse().SequenceEqual(w)) ?? string.Empty;
}