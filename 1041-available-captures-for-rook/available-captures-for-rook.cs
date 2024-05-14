public class Solution
{
    public int NumRookCaptures(char[][] board)
    {
        var result = 0;
        var n = board.Length;

        for (var i = 0; i < n; i++)
        {
            Span<int> pawns = stackalloc int[4];

            for (var j = 0; j < n; j++)
            {
                var e = n - j - 1;
            
                CheckCell(i, j, ref pawns[0]);
                CheckCell(i, e, ref pawns[1]);
                CheckCell(j, i, ref pawns[2]);
                CheckCell(e, i, ref pawns[3]);
            }
        }

        return result;

        void CheckCell(int i, int j, ref int pawn)
        {
            _ = board[i][j] switch
            {
                'p' => pawn = 1,
                'B' => pawn = 0,
                'R' => result += pawn,
                '.' => pawn,
            };
        }
    }
}