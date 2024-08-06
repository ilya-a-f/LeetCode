public class Solution
{
    public int WinningPlayerCount(int n, int[][] pick) =>
    (
        from p in pick
        group p[1] by p[0] into player
        let counts = from color in player
                     group color by color into colors
                     select colors.Count()
        where player.Key < counts.Max()
        select player.Key
    ).Count();
}