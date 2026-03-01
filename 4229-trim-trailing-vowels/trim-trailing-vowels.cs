public class Solution
{
    public unsafe string TrimTrailingVowels(string s)
    {
        var length = s.Length;

        while (length > 0 && IsVowel(s[length - 1]))
            length -= 1;

        var span = s.AsSpan(..length);
        return new string(span);

        static bool IsVowel(char c) =>
            c == 'a' || c == 'e' || c == 'i' || c == 'o' || c =='u';
    }
}