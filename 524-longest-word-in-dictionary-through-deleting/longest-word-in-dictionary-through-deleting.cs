public class Solution
{
    public string FindLongestWord(string s, IList<string> dictionary)
    {
        var result = string.Empty;

        foreach (var word in dictionary)
        {
            if (CanBeFormed(word))
            {            
                if (word.Length > result.Length ||
                    word.Length == result.Length &&
                    StringComparer.Ordinal.Compare(word, result) < 0)
                    result = word;
            }
        }

        return result;

        bool CanBeFormed(string word)
        {
            var i = 0;

            foreach (var c in word)
            {
                while (i < s.Length && s[i] != c)
                    i++;
                
                if (i == s.Length)
                    return false;
                else
                    i++;
            }

            return true;
        }
    }
}