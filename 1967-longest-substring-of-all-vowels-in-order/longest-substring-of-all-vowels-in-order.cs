public class Solution
{
    public int LongestBeautifulSubstring(string word)
    {
        var i = 0;
        var result = 0;

        while (i < word.Length)
        {
            while (i < word.Length && word[i] != 'a')
                i++;

            var start = i;

            if (TryEatVowel('a') &&
                TryEatVowel('e') &&
                TryEatVowel('i') &&
                TryEatVowel('o') &&
                TryEatVowel('u'))
                    result = Math.Max(result, i - start);
        }

        return result;

        bool TryEatVowel(char vowel)
        {
            if (i >= word.Length || word[i] != vowel)
                return false;

            while (i < word.Length && word[i] == vowel)
                i++;

            return true;
        }
    }
}