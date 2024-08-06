public class Solution
{
    public int WinningPlayerCount(int n, int[][] pick) => pick
        .GroupBy(p => p[0])
        .Count(g => g.GroupBy(p => p[1]).Max(gr => gr.Count()) > g.Key);
}