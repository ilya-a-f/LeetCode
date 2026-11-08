public class Solution
{
    const int xSize = 8;
    const int ySize = 8;
    const bool Queen = true;

    static readonly (int, int)[] Directions =
    {
        (-1, -1), (-1, -0), (-1, +1),
        (-0, -1),           (+0, +1),
        (+1, -1), (+1, +0), (+1, +1),
    };

    public IList<IList<int>> QueensAttacktheKing(int[][] queens, int[] king)
    {
        var (xKing, yKing) = (king[0], king[1]);
        Span<bool> board = stackalloc bool[ySize * xSize];
        var result = new List<IList<int>>(Directions.Length);

        foreach (var queen in queens)
        {
            var xQueen = queen[0];
            var yQueen = queen[1];
            var pos = Pos(xQueen, yQueen);
            board[pos] = Queen;
        }

        foreach (var (dx, dy) in Directions)
        {
            var (x, y) = (xKing + dx, yKing + dy);

            for (; IsValid(x, y); x += dx, y += dy)
            {
                if (board[Pos(x, y)] == Queen)
                {
                    result.Add(new[] { x, y });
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