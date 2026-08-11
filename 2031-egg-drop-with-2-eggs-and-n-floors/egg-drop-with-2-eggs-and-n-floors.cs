public class Solution
{
    public int TwoEggDrop(int n)
    {
        var minMoves = new int[n + 1];
        Array.Fill(minMoves, int.MaxValue);
        minMoves[0] = 0;

        for (var floor = 1; floor <= n; floor++)
        for (var first = 1; first <= floor; first++)
        {
            var movesIfSurvives = minMoves[floor - first] + 1;
            var movesWorstCase = Math.Max(movesIfSurvives, first);
            minMoves[floor] = Math.Min(minMoves[floor], movesWorstCase);
        }

        return minMoves[n];
    }
}