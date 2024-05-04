public class Solution
{
    public string FirstPalindrome(string[] words) =>
        words.FirstOrDefault(word => word.Reverse().SequenceEqual(word), string.Empty);
}