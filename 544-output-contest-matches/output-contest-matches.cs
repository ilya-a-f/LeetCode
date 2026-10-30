public class Solution
{
    public string FindContestMatch(int n)
    {
        var matches = new List<string>(n);

        for (var t = 1; t <= n; t++)
            matches.Add(t.ToString());

        for (var r = 0; r < int.Log2(n); r++)
        for (var i = 0; i < matches.Count; i++)
        {
            matches[i] = $"({matches[i]},{matches[^1]})";
            matches.RemoveAt(matches.Count - 1);
        }

        return matches[0];
    }
}