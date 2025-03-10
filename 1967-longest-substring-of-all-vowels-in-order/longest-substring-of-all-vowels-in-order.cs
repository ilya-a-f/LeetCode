public class Solution
{
    char NextVowel(char chr) => chr switch
    {
        '^' => 'a',
        'a' => 'e',
        'e' => 'i',
        'i' => 'o',
        'o' => 'u',
        'u' => '$',
    };

    public int LongestBeautifulSubstring(string word)
    {
        var prev = '^';
        var length = 0;
        var result = 0;

        for (var i = 0; i < word.Length; i++)
        {
            if (word[i] == prev || word[i] == NextVowel(prev))
            {
                prev = word[i];
                length += 1;
            }
            else
            {
                prev = word[i] == 'a' ? 'a' : '^';
                length = word[i] == 'a' ? 1 : 0;
            }

            if (NextVowel(prev) == '$')
                result = Math.Max(result, length);
        }

        return result;
    }
}