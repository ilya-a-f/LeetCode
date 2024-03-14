public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2) =>
    (
        from w in $"{s1} {s2}".Split()
        group w by w into gr
        where gr.Count() == 1
        select gr.Key
    ).ToArray();
}