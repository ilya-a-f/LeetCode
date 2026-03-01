public class Solution
{
    static readonly int vowels =
        1 << 'a' | 1 << 'e' | 1 << 'i' | 1 << 'o' | 1 << 'u';

    static bool IsVowel(char c) => (1 << c & vowels) != 0;

    public unsafe string TrimTrailingVowels(string s)
    {
        var span = s.AsSpan();

        while (!span.IsEmpty && IsVowel(span[^1]))
            span = span[..^1];

        return new string(span);
    }
}