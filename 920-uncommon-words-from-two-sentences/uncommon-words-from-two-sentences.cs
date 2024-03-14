public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2) =>
    (
        from word in s1.Split().Concat(s2.Split())
        group word by word into gr
        where gr.Count() == 1
        select gr.Key
    ).ToArray();
}