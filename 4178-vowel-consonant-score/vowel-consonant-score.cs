public class Solution
{
    public int VowelConsonantScore(string s)
    {
        int c = 0, v = 0;

        foreach (var chr in s)
        {
            v += IsVowel(chr) ? 1 : 0;
            c += IsConsonant(chr) ? 1 : 0;
        }

        var score = c > 0 ? v / c : 0;
        return score;
    }

    public static bool IsVowel(char chr) =>
        "aeiou".Contains(chr);

    public static bool IsConsonant(char chr) =>
        char.IsLetter(chr) && !IsVowel(chr);
}