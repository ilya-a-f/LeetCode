public class Solution
{
    static HashSet<char> vowels = new("aeiou");

    public int VowelConsonantScore(string s)
    {
        int c = 0, v = 0;

        foreach (var chr in s)
        {
            if (vowels.Contains(chr))
                v += 1;
            else if (char.IsLetter(chr))
                c += 1;
        }

        var score = c > 0 ? v / c : 0;
        return score;
    }
}