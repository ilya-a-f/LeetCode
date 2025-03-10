public class Solution
{
    public int LongestBeautifulSubstring(string word)
    {
        var index = 0;
        var result = 0;

        while (index < word.Length)
        {
            var start = index;

            if (EatVowel('a') &&
                EatVowel('e') &&
                EatVowel('i') &&
                EatVowel('o') &&
                EatVowel('u'))
                    result = Math.Max(result, index - start);

            if (index != word.Length && word[index] != 'a')
                index++;
        }

        return result;

        bool EatVowel(char c)
        {
            if (index == word.Length || word[index] != c)
                return false;

            while (index < word.Length && word[index] == c)
                index++;
            
            return true;
        }
    }
}