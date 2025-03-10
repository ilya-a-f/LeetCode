public class Solution
{
    public int LongestBeautifulSubstring(string word)
    {
        var index = 0;
        var result = 0;

        while (index < word.Length)
        {
            TryEatVowel('u');
            TryEatVowel('o');
            TryEatVowel('i');
            TryEatVowel('e');

            var start = index;

            if (TryEatVowel('a') &&
                TryEatVowel('e') &&
                TryEatVowel('i') &&
                TryEatVowel('o') &&
                TryEatVowel('u'))
                    result = Math.Max(result, index - start);
        }

        return result;

        bool TryEatVowel(char vowel)
        {
            if (index >= word.Length || word[index] != vowel)
                return false;

            while (index < word.Length && word[index] == vowel)
                index++;

            return true;
        }
    }
}