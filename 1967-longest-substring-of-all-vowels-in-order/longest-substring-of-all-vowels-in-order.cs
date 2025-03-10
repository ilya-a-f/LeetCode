public class Solution
{
    public int LongestBeautifulSubstring(string word)
    {
        var index = 0;
        var result = 0;

        for (;index < word.Length;)
        {
            if (word[index] != 'a')
                index++;

            var start = index;

            if ("aeiou".All(TryEatVowel))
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