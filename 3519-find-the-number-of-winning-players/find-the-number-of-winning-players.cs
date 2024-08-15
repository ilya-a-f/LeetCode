public class Solution
{
    public int WinningPlayerCount(int n, int[][] pick) => pick
        .GroupBy(p => (player: p[0], color: p[1]))
        .Where(g => g.Count() > g.Key.player)
        .Select(g => g.Key.player)
        .Distinct()
        .Count();
}