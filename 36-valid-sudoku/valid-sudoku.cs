public class Solution
{
    const int n = 9;

    public bool IsValidSudoku(char[][] board)
    {
        Span<int> rows = stackalloc int[n];
        Span<int> cols = stackalloc int[n];
        Span<int> boxs = stackalloc int[n];

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            if (char.IsDigit(board[i][j]))
            {
                var k = i / 3 * 3 + j / 3;
                var mask = 1 << (board[i][j] - '0');

                if ((mask & (rows[i] | cols[j] | boxs[k])) != 0)
                    return false;

                rows[i] |= mask;
                cols[j] |= mask;
                boxs[k] |= mask;
            }
        }

        return true;
    }
}