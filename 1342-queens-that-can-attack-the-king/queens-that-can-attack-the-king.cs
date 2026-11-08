public class Solution
{
    public IList<IList<int>> QueensAttacktheKing(int[][] queens, int[] king)
    {
        Span<bool> board = stackalloc bool[8 * 8];
        var result = new List<IList<int>>();

        foreach (var queen in queens)
        {
            var pos = Pos(queen[0], queen[1]);
            board[pos] = true;
        }

        for (var dx = -1; dx <= +1; dx++)
        for (var dy = -1; dy <= +1; dy++)
        {
            if (dx == 0 && dy == 0)
                continue;

            var (x, y) = (king[0], king[1]);

            for (; IsValid(x, y); x += dx, y += dy)
            {
                if (board[Pos(x, y)])
                {
                    result.Add([x, y]);
                    break;
                }
            }
        }

        return result;

        static int Pos(int x, int y) => x * 8 + y;

        static bool IsValid(int x, int y) =>
            x >= 0 && x < 8 &&
            y >= 0 && y < 8;
    }
}