public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2) =>
        Enumerable.Empty<string>()
            .Concat(s1
                .Split()
                .GroupBy(w => w)
                .Where(g => g.Count() == 1)
                .Select(g => g.Key)
                .Except(s2.Split()))
            .Concat(s2
                .Split()
                .GroupBy(w => w)
                .Where(g => g.Count() == 1)
                .Select(g => g.Key)
                .Except(s1.Split()))
            .ToArray();
}