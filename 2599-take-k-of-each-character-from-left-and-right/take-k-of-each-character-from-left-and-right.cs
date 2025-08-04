public class Solution
{
    public int TakeCharacters(string s, int k)
    {
        var chars = new int[3];
        Array.Fill(chars, -k);
        var maxLength = 0;

        foreach (var c in s)
            chars[c - 'a'] += 1;
        
        if (chars.Any(int.IsNegative))
            return -1;

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            chars[s[end] - 'a'] -= 1;

            while (chars.Any(int.IsNegative))
                chars[s[beg++] - 'a'] += 1;

            maxLength = Math.Max(maxLength, end - beg + 1);
        }

        return s.Length - maxLength;
    }
}