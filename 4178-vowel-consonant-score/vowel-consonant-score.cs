public class Solution
{
    static HashSet<char> vowels = new("aeiou");

    public int VowelConsonantScore(string s)
    {
        int c = 0, v = 0;

        foreach (var chr in s)
        {
            var isVowel = vowels.Contains(chr);
            v += char.IsLetter(chr) && isVowel ? 1 : 0;
            c += char.IsLetter(chr) && !isVowel ? 1 : 0;
        }

        var score = c > 0 ? v / c : 0;
        return score;
    }
}