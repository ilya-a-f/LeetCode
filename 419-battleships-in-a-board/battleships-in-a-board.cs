public class Solution
{
    public int CountBattleships(char[][] board)
    {
        var result = 0;
        var m = board.Length;
        var n = board[0].Length;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (board[i][j] == 'X' &&
                (i == 0 || board[i - 1][j] == '.') &&
                (j == 0 || board[i][j - 1] == '.'))
                result += 1;
        }

        return result;
    }
}