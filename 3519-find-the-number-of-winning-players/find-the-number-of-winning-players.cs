public class Solution
{
    public int WinningPlayerCount(int n, int[][] pick) => pick
        .GroupBy(p => p[0])
        .Count(g => g.GroupBy(c => c[1], (_, gr) => gr.Count()).Max() > g.Key);
}