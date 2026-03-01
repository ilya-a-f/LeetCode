using System.Buffers;

public class Solution
{
    private readonly static SearchValues<char> vowels =
        SearchValues.Create("aeiou");

    public string TrimTrailingVowels(string s) =>
        s[0..(s.AsSpan().LastIndexOfAnyExcept(vowels) + 1)];
}