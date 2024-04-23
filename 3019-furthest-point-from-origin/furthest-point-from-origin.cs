public class Solution
{
    public int FurthestDistanceFromOrigin(string moves) =>
        moves.Aggregate(
            seed: (_: 0, L: 0, R: 0),
            func: (a, c) =>
            (
                a._ + (c == '_' ? 1 : 0),
                a.L + (c == 'L' ? 1 : 0),
                a.R + (c == 'R' ? 1 : 0)
            ),
            resultSelector: a => a._ + Math.Abs(a.L - a.R));
}