public class Solution
{
    public int MaxVowels(string s, int k)
    {
        var result = 0;
        var vowels = 0;

        for (var i = 0; i < s.Length; i++)
        {
            vowels += IsVowel(s[i]) ? 1 : 0;
            vowels -= i - k >= 0 && IsVowel(s[i - k]) ? 1 : 0;
            result = Math.Max(result, vowels);
        }

        return result;
    }

    bool IsVowel(char c) => c switch
    {
        'a' or 'e' or 'i' or 'o' or 'u' => true,
        _ => false,
    };
}