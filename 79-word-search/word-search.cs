public class Solution
{
    public bool Exist(char[][] board, string word)
    {
        var m = board.Length;
        var n = board[0].Length;
        var visited = new bool[m, n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (TryNext(i, j, 0))
                return true;
        }

        return false;

        bool TryNext(int row, int col, int index)
        {
            if (index == word.Length)
                return true;

            if (row < 0 || row >= m ||
                col < 0 || col >= n)
                return false;

            if (board[row][col] != word[index])
                return false;

            if (visited[row, col])
                return false;
            else
                visited[row, col] = true;

            if (TryNext(row + 1, col, index + 1) ||
                TryNext(row - 1, col, index + 1) ||
                TryNext(row, col + 1, index + 1) ||
                TryNext(row, col - 1, index + 1))
                return true;

            visited[row, col] = false;
            return false;
        }
    }
}