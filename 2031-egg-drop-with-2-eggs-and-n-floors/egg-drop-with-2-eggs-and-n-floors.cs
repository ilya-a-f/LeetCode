public class Solution
{
    public int TwoEggDrop(int n)
    {
        var minMoves = new int[n + 1];

        for (var floor = 1; floor <= n; floor++)
        {
            minMoves[floor] = int.MaxValue;

            for (var first = 1; first <= floor; first++)
            {
                var movesIfSurvives = 1 + minMoves[floor - first];
                var movesWorstCase = Math.Max(movesIfSurvives, first);
                minMoves[floor] = Math.Min(minMoves[floor], movesWorstCase);
            }
        }

        return minMoves[n];
    }
}