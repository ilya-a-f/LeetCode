using static System.StringComparer;

public class Solution
{
    public string FindLongestWord(string s, IList<string> dictionary)
    {
        var order = dictionary.OrderBy(w => (-w.Length, w));

        foreach (var word in order)
        {
            var i = 0;
            var canBeFormed = true;

            foreach (var c in word)
            {
                while (i < s.Length && s[i] != c)
                    i++;
                
                if (i == s.Length)
                {
                    canBeFormed = false;
                    break;
                }
                else
                    i++;
            }

            if (canBeFormed)
                return word;
        }

        return string.Empty;
    }
}