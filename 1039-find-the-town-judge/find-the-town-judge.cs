public class Solution
{
    public int FindJudge(int n, int[][] trust)
    {
        var trustDict = new Dictionary<int, int>();
        var hasTrust = new HashSet<int>();

        foreach (var tr in trust)
        {
            hasTrust.Add(tr[0]);
            trustDict.TryGetValue(tr[1], out var count);
            trustDict[tr[1]] = count + 1;
        }

        for (int i = 1; i <= n; i++)
        {
            trustDict.TryGetValue(i, out var count);
            if (!hasTrust.Contains(i) && count == n - 1)
            {
                return i;
            }
        }

        return -1;
    }
}