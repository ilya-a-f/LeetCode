public class Solution
{
    public void GameOfLife(int[][] board)
    {
        var m = board.Length;
        var n = board[0].Length;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            var count = 0;

            foreach (var (r, c) in neighbors)
            {
                var row = i + r;
                var col = j + c;

                if (row >= 0 && row < m && col >= 0 && col < n)
                    count += board[row][col] & 1;
            }

            var next = count switch
            {
                < 2 or > 3 => 0,
                2 => board[i][j],
                3 => 1,
            };

            board[i][j] |= next << 1;
        }

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
            board[i][j] >>= 1;
    }

    static readonly IReadOnlyList<(int, int)> neighbors =
    [
        (-1, -1), (-1, 0), (-1, +1),
        ( 0, -1),          ( 0, +1),
        (+1, -1), (+1, 0), (+1, +1),
    ];
}