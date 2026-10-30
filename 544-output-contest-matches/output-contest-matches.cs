public class Solution
{
    public string FindContestMatch(int n)
    {
        var matches = new List<string>(n);

        for (var i = 1; i <= n; i++)
            matches.Add(i.ToString());

        for (var r = 0; r < int.Log2(n); r++)
        for (var i = 0; i < matches.Count; i++)
        {
            matches[i] = $"({matches[i]},{matches[^1]})";
            matches.RemoveAt(matches.Count - 1);
        }

        return matches[0];
    }
}