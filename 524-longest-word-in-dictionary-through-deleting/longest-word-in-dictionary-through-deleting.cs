using static System.StringComparer;

public class Solution
{
    public string FindLongestWord(string s, IList<string> dictionary)
    {
        var result = string.Empty;

        foreach (var word in dictionary)
        {
            if (word.Length < result.Length)
                continue;

            if (!CanBeFormed(s, word))
                continue;

            if (word.Length > result.Length ||
                Ordinal.Compare(word, result) < 0)
                result = word;
        }

        return result;

        static bool CanBeFormed(string s, string word)
        {
            int i=0;
            int j=0;
            int matchCount=0;

            while(i<s.Length && j<word.Length && word.Length <= s.Length){
                if(s[i] == word[j]){
                    matchCount++;
                    j++;
                }
                i++;
            }

            return matchCount == word.Length;
        }
    }
}