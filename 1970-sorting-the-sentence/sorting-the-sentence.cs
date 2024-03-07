public class Solution
{
    public string SortSentence(string s) =>
        string.Join(" ", s.Split().OrderBy(w => w[^1]).Select(w => w[..^1]));

                /*
        string.Join(" ", s.Split().OrderBy(w => w[^1]).Select(w => w[..^1]));
        string.Join(" ", from w in s.Split() orderby w[^1..] select w[..^1]);
        */
}