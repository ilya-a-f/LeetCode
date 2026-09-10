public class Solution
{
    public int CountDivisibleSubstrings(string word)
    {
        var result = 0;
        var prefix = new int[word.Length + 1];

        for (var i = 0; i < word.Length; i++)
            prefix[i + 1] = prefix[i] + CharToDigit(word[i]);

        for (var i = 0; i < prefix.Length - 1; i++)
        for (var j = i + 1; j < prefix.Length; j++)
        {
            if ((prefix[j] - prefix[i]) % (j - i) == 0)
                result += 1;
        }

        return result;
        
    }

    int CharToDigit(char c) => (c - 'a' + 4) / 3;
}