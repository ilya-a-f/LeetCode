public class Solution
{
    public string TrimTrailingVowels(string s) =>
        s[0..(s.AsSpan().LastIndexOfAnyExcept("aeiou") + 1)];
}