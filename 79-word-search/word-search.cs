public class Solution
{
    public bool Exist(char[][] board, string word)
    {
        var m = board.Length;
        var n = board[0].Length;
        var visited = new bool[m, n];
        
        if (!OrientWordFromRarerEnd(ref word))
            return false;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (TryNext(i, j, 0))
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

        bool TryNext(int row, int col, int index)
        {
            if (index == word.Length)
                return true;

            if (row < 0 || row >= m ||
                col < 0 || col >= n ||
                visited[row, col])
                return false;

            if (board[row][col] != word[index])
                return false;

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