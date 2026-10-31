public class Solution
{
    public int MinMoves(int[][] rooks)
    {
        var result = 0;
        var n = rooks.Length;
        var (h, dh) = (new int[n], 0);
        var (v, dv) = (new int[n], 0);

        foreach (var rook in rooks)
        {
            h[rook[0]] += 1;
            v[rook[1]] += 1;
        }

        for (var i = 0; i < n; i++)
        {
            result += Math.Abs(dh += h[i] - 1);
            result += Math.Abs(dv += v[i] - 1);
        }

        return result;
    }
}