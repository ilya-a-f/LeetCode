public class Solution
{
    public IList<IList<int>> LargeGroupPositions(string s)
    {
        return SplitGroups(s)
            .Where(g => g.end - g.start + 1 >= 3)
            .Select(g => new[] { g.start, g.end })
            .ToList<IList<int>>();
    }

    public IEnumerable<(int start, int end)> SplitGroups(string s)
    {
        for (int start = 0, end = 0; end < s.Length; end++)
        {
            if (end == s.Length - 1 || s[start] != s[end + 1])
            {
                yield return (start, end);
                start = end + 1;
            }
        }
    }
}