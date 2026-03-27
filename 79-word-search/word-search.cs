public class Solution
{
    public bool Exist(char[][] board, string word)
    {
        var m = board.Length;
        var n = board[0].Length;
        Span<bool> visited = stackalloc bool[m * n];

        if (!OrientWordFromRarerEnd(ref word))
            return false;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (board[i][j] != word[0])
                continue;

            if (TryNext(i, j, 0, visited))
                return true;
        }

        return false;

        bool OrientWordFromRarerEnd(ref string word)
        {
            Span<int> freq = stackalloc int['z' + 1];

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                freq[board[i][j]] += 1;
            }

            var firstFreq = freq[word[0]];
            var lastFreq = freq[word[^1]];

            foreach (var c in word)
            {
                if (--freq[c] < 0)
                    return false;
            }

            if (firstFreq > lastFreq)
            {
                var buffer = word.ToCharArray();
                Array.Reverse(buffer);
                word = new string(buffer);
            }

            return true;
        }

        bool TryNext(int row, int col, int index, Span<bool> visited)
        {
            var i = row * n + col;

            if (index == word.Length)
                return true;

            if (row < 0 || row >= m ||
                col < 0 || col >= n)
                return false;

            if (visited[i] || board[row][col] != word[index])
                return false;

            visited[i] = true;

            if (TryNext(row + 1, col, index + 1, visited) ||
                TryNext(row - 1, col, index + 1, visited) ||
                TryNext(row, col + 1, index + 1, visited) ||
                TryNext(row, col - 1, index + 1, visited))
                return true;

            visited[i] = false;
            return false;
        }
    }
}