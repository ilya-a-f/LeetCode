public class Solution
{
    const int xSize = 8;
    const int ySize = 8;

    public IList<IList<int>> QueensAttacktheKing(int[][] queens, int[] king)
    {
        var result = new List<IList<int>>();
        var (xKing, yKing) = (king[0], king[1]);
        Span<bool> board = stackalloc bool[ySize * xSize];

        foreach (var queen in queens)
        {
            var xQueen = queen[0];
            var yQueen = queen[1];
            var pos = Pos(xQueen, yQueen);
            board[pos] = true;
        }

        for (var dx = -1; dx <= +1; dx++)
        for (var dy = -1; dy <= +1; dy++)
        {
            if (dx == 0 && dy == 0)
                continue;

            var (x, y) = (xKing + dx, yKing + dy);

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

        static int Pos(int x, int y) => y * xSize + x;

        static bool IsValid(int x, int y) =>
            x >= 0 && x < xSize &&
            y >= 0 && y < ySize;
    }
}