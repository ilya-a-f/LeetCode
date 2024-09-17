public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var common = new HashSet<string>();
        var result = new HashSet<string>();
        UncommonFromSentence(s1);
        UncommonFromSentence(s2);
        return result.ToArray();

        void UncommonFromSentence(string s)
        {
            foreach (var word in s.Split())
            {
                if (common.Add(word))
                    result.Add(word);
                else
                    result.Remove(word);
            }
        }
    }
}