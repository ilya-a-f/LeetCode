using static System.StringComparer;

public class Solution
{
    public string FindLongestWord(string s, IList<string> dictionary)
    {
        var result = string.Empty;

        foreach (var word in dictionary)
        {
            if (word.Length < result.Length ||
                word.Length > s.Length ||
                !CanBeFormed(word))
                continue;

            if (word.Length > result.Length ||
                string.CompareOrdinal(word, result) < 0)
                result = word;
        }

        return result;

        bool CanBeFormed(string word)
        {
            var i = 0;

            foreach (var c in s)
            {
                if (c != word[i])
                    continue;

                if (++i == word.Length)
                    break;
            }

            return i == word.Length;
        }
    }
}