public class Solution
{
    public IList<IList<int>> LargeGroupPositions(string s)
    {
        return SplitGroups(s).Where(a => a[1] - a[0] + 1 >= 3).ToList<IList<int>>();
    }

    public IEnumerable<int[]> SplitGroups(string s)
    {
        var start = 0;
        var end = 0;

        while (end < s.Length)
        {
            if (s[start] != s[end])
            {
                yield return [start, end - 1];
                start = end;
            }

            end += 1;
        }

        if (start != end)
            yield return [start, end - 1];
    }
}