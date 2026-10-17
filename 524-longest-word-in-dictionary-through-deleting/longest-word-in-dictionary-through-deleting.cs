using static System.StringComparer;

public class Solution
{
    public string FindLongestWord(string s, IList<string> dictionary)
    {
        var order = dictionary
            .OrderByDescending(w => w.Length)
            .ThenBy(w => w, Ordinal);

        foreach (var word in order)
        {
            if (CanBeFormed(word))
                return word;
        }

        return string.Empty;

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