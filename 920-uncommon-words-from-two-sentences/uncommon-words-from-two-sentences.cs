public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var result = new HashSet<string>();
        var unique = new HashSet<string>();
        UncommonFromSentence(s1);
        UncommonFromSentence(s2);
        return result.ToArray();

        void UncommonFromSentence(string s)
        {
            foreach (var word in s.Split())
            {
                if (unique.Add(word))
                    result.Add(word);
                else
                    result.Remove(word);
            }
        }
    }
}