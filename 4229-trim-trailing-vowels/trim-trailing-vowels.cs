public class Solution
{
    static readonly int vowels =
        1 << 'a' | 1 << 'e' | 1 << 'i' | 1 << 'o' | 1 << 'u';

    public unsafe string TrimTrailingVowels(string s)
    {
        var length = s.Length;

        while (length > 0 && (1 << (s[length - 1]) & vowels) != 0)
            length -= 1;

        var span = s.AsSpan(..length);
        return new string(span);            
    }
}