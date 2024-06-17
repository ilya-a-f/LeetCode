public class Solution
{
    public int MaxVowels(string s, int k)
    {
        var result = 0;
        var vowels = 0;

        for (var i = 0; i < s.Length; i++)
        {
            vowels += IsVowel(s[i]);
            vowels -= IsVowel(i >= k ? s[i - k] : '\0');
            result = Math.Max(result, vowels);
        }

        return result;
    }

    int IsVowel(char c) => c switch
    {
        'a' or 'e' or 'i' or 'o' or 'u' => 1,
        _ => 0,
    };
}