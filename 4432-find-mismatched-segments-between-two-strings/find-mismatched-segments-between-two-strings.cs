public class Solution
{
    public IList<IList<string>> FindMismatchedSegments(string s1, string s2)
    {
        var result = new List<IList<string>>();

        for (int i = 0, start = 0; i <= s1.Length; i++)
        {
            if (i < s1.Length && s1[i] != s2[i])
                continue;

            if (i != start)
                result.Add(new[] { s1[start..i], s2[start..i] });

            start = i + 1;
        }

        return result;
    }
}