public class Solution
{
    public string SortSentence(string s) =>
        new StringBuilder()
            .AppendJoin(" ",
                s.Split().OrderBy(w => w[^1]).Select(w => w[..^1]))
            .ToString();
}