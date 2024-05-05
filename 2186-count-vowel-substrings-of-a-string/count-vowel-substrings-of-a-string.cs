public class Solution
{
    int vowels = 1 << 'a' | 1 << 'e' | 1 << 'i' | 1 << 'o' | 1 << 'u';

    public int CountVowelSubstrings(string word)
    {
        var seen = 0;
        var result = 0;

        for (var i = 0; i < word.Length; i++, seen = 0)
        for (var j = i; j < word.Length; j++)
        {
            var letter = 1 << word[j];
            if ((vowels & letter) != 0)
                seen |= letter;
            else
                break;                

            if ((seen & vowels) == vowels)
                result += 1;
        }

        return result;
    }
}