public class Solution
{
    static int vowels = "aeiou".Aggregate(0, (a, c) => a | 1 << c);

    static bool IsVowel(char c) => (vowels & 1 << c) != 0;

    public int MaxVowels(string s, int k)
    {
        var result = 0;
        var current = 0;

        for (var i = 0; i < s.Length; i++)
        {
            if (IsVowel(s[i]))
                current += 1;

            if (i - k >= 0 && IsVowel(s[i - k]))
                current -= 1;

            result = Math.Max(result, current);
        }

        return result;
    }
}