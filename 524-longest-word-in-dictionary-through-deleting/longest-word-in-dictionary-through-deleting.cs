using static System.StringComparer;

public class Solution
{
    public string FindLongestWord(string s, IList<string> dictionary)
    {
        var order = dictionary.OrderBy(w => (-w.Length, w));

        foreach (var word in order)
        {
            int i=0;
            int j=0;
            int matchCount=0;

            var canBeFormed = true;

            while(i<s.Length && j<word.Length && word.Length <= s.Length){
                if(s[i] == word[j]){
                    matchCount++;
                    j++;
                }
                i++;
            }
            //Console.WriteLine(word);
            if(matchCount == word.Length)
                return word;
        }

        return string.Empty;
    }
}