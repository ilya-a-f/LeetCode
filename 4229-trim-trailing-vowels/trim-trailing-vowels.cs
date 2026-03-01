public class Solution
{
    private static System.Buffers.SearchValues<char> Vowels =
        System.Buffers.SearchValues.Create("aeiou");

    public string TrimTrailingVowels(string s) =>
        s[0..(s.AsSpan().LastIndexOfAnyExcept(Vowels) + 1)];
}