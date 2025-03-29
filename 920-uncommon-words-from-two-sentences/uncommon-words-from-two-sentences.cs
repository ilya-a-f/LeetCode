public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2) => (s1 + " " + s2)
        .Split()
        .GroupBy(w => w)
        .Where(gr => gr.Count() == 1)
        .Select(gr => gr.Key)
        .ToArray();
}