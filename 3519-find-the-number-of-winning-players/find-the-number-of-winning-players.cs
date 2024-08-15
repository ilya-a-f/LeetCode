public class Solution
{
    public int WinningPlayerCount(int n, int[][] pick) => pick
        .GroupBy(p => (Player: p[0], Color: p[1]))
        .Where(g => g.Count() > g.Key.Player)
        .DistinctBy(g => g.Key.Player)
        .Count();
}