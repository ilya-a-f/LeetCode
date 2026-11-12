public class Solution
{
    public IList<IList<string>> FindMismatchedSegments(string s1, string s2)
    {
        var result = new List<IList<string>>();

        for (int i = 0, j = 0; i <= s1.Length; i++)
        {
            if (i < s1.Length && s1[i] != s2[i])
                continue;

            if (i != j)
                result.Add([s1[j..i], s2[j..i]]);

            j = i + 1;
        }

        return result;
    }
}