public class Solution
{
    public int FurthestDistanceFromOrigin(string moves) =>
        moves.Aggregate(
            seed: (u: 0, l: 0, r: 0),
            func: (a, c) =>
            (
                a.u + (c == '_' ? 1 : 0),
                a.l + (c == 'L' ? 1 : 0),
                a.r + (c == 'R' ? 1 : 0)
            ),
            resultSelector: a => a.u + Math.Abs(a.l - a.r));
}