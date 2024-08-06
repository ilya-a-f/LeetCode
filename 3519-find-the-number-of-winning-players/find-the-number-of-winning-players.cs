public class Solution
{
    public int WinningPlayerCount(int n, int[][] picks) => picks
        .GroupBy(pick => pick[0])
        .Count(gr => gr.Key < gr.GroupBy(c => c[1]).Max(gr => gr.Count()));
}