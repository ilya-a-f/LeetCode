public class Solution
{
    public int MinMoves(int[][] rooks)
    {
        var n = rooks.Length;
        var h = new int[n];
        var v = new int[n];
        var result = 0;

        foreach (var rook in rooks)
        {
            h[rook[0]] += 1;
            v[rook[1]] += 1;
        }

        var dh = 0;
        var dv = 0;

        for (var i = 0; i < n; i++)
        {
            dh += h[i] - 1;
            dv += v[i] - 1;
            result += Math.Abs(dh);
            result += Math.Abs(dv);
        }

        return result;
    }
}