public class Solution
{
    private static System.Buffers.SearchValues<char> vowels =
        System.Buffers.SearchValues.Create("aeiou");

    public string TrimTrailingVowels(string s) =>
        s[0..(s.AsSpan().LastIndexOfAnyExcept(vowels) + 1)];
}