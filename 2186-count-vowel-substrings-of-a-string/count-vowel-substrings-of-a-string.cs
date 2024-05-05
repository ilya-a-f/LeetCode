public class Solution
{
    static int vowels = "aeiou".Aggregate(0, (a, c) => a | (1 << c));

    public int CountVowelSubstrings(string word)
    {
        var seen = 0;
        var result = 0;

        for (var i = 0; i < word.Length; i++, seen = 0)
        for (var j = i; j < word.Length; j++)
        {
            var ch = 1 << word[j];

            if ((vowels & ch) == 0)
                break;

            seen |= ch;

            if ((seen & vowels) == vowels)
                result += 1;
        }

        return result;
    }
}