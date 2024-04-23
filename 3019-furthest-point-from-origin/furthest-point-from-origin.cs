public class Solution
{
    public int FurthestDistanceFromOrigin(string moves) =>
        moves.Aggregate(
            seed: (_: 0, L: 0, R: 0),
            func: (a, m) =>
            (
                a._ + (m == '_' ? 1 : 0),
                a.L + (m == 'L' ? 1 : 0),
                a.R + (m == 'R' ? 1 : 0)
            ),
            resultSelector: a => a._ + Math.Abs(a.L - a.R));
}