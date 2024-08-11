public class Solution
{
    const int n = 9;

    public bool IsValidSudoku(char[][] board)
    {
        Span<int> rows = stackalloc int[n];
        Span<int> cols = stackalloc int[n];
        Span<int> boxx = stackalloc int[n];

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            if (board[i][j] == '.')
                continue;
                
            var k = i / 3 * 3 + j / 3;
            var digit = board[i][j] - '0';
            var mask = 1 << digit;

            if ((rows[i] & mask) != 0 ||
                (cols[j] & mask) != 0 ||
                (boxx[k] & mask) != 0)
                return false;

            rows[i] |= mask;
            cols[j] |= mask;
            boxx[k] |= mask;            
        }

        return true;
    }
}