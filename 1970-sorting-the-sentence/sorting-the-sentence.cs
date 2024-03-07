public class Solution
{
    public string SortSentence(string s)
    {
        var result =
            from w in s.Split()
            let word = w[..^1]
            let pos = w[^1..]
            orderby pos
            select word;

        return string.Join(" ", result);
    }
}