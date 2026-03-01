public class Solution
{
    static readonly int vowels =
        1 << 'a' | 1 << 'e' | 1 << 'i' | 1 << 'o' | 1 << 'u';

    static bool IsVowel(char c) => (1 << c & vowels) != 0;

    public unsafe string TrimTrailingVowels(string s)
    {
        var length = s.Length;
        while (length > 0 && IsVowel(s[length - 1]))
            length -= 1;

        var span = s.AsSpan(..length);
        return new string(span);
    }
}