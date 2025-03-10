public class Solution
{
    public int LongestBeautifulSubstring(string word)
    {
        var index = 0;
        var result = 0;

        for (;index < word.Length; index++)
        {
            if (word[index] != 'a')
                continue;

            var start = index;

            if (TryEatVowel('a') &&
                TryEatVowel('e') &&
                TryEatVowel('i') &&
                TryEatVowel('o') &&
                TryEatVowel('u'))
                    result = Math.Max(result, index - start);
            
            index--;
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