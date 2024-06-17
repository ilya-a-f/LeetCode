public class Solution
{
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

    bool IsVowel(char c) => c switch
    {
        'a' or 'e' or 'i' or 'o' or 'u' => true,
        _ => false,
    };
}