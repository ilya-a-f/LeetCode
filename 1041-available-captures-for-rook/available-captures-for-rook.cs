public class Solution
{
    public int NumRookCaptures(char[][] board)
    {
        var result = 0;
        var n = board.Length;
        var pawns = new int[4];

        for (var i = 0; i < n; i++, Array.Clear(pawns))
        for (var j = 0; j < n; j++)
        {
            var k = n - j - 1;
            CheckCell(i, j, ref pawns[0]);
            CheckCell(i, k, ref pawns[1]);
            CheckCell(j, i, ref pawns[2]);
            CheckCell(k, i, ref pawns[3]);
        }

        return result;

        int CheckCell(int i, int j, ref int pawn) => board[i][j] switch
        {
            'p' => pawn = 1,
            'B' => pawn = 0,
            'R' => result += pawn,
            '.' => pawn,
        };
    }
}