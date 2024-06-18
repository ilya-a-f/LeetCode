public class Solution
{
    public int MaxVowels(string s, int k)
    {
        var vowels = s.Take(k).Sum(IsVowel);
        var result = vowels;

        for (var i = k; i < s.Length; i++)
        {
            vowels += IsVowel(s[i]);
            vowels -= IsVowel(s[i - k]);
            result = Math.Max(result, vowels);
        }

        return result;

        int IsVowel(char c) => c switch
        {
            'a' or 'e' or 'i' or 'o' or 'u' => 1,
            _ => 0,
        };
    }
}