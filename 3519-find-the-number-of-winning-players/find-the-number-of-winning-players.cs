public class Solution
{
    public int WinningPlayerCount(int n, int[][] picks) =>
    (
        from pick in picks
        let player = pick[0]
        let color = pick[1]
        group color by player into colors
        let max = colors.GroupBy(c => c).Max(gr => gr.Count())
        where max > colors.Key
        select colors.Key
    ).Count();
}