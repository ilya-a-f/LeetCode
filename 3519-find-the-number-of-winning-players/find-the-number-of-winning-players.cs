public class Solution
{
    public int WinningPlayerCount(int n, int[][] pick) => pick
        .GroupBy(p => (player: p[0], p[1]))
        .Where(g => g.Count() > g.Key.player)
        .GroupBy(g => g.Key.player)
        .Count();
}