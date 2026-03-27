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
                freq[board[i][j]] += 1;

            // Extend rarity scoring to first 2 vs last 2 chars (non-overlapping when L >= 4,
            // degrades gracefully to terminal-only comparison for shorter words)
            var prefixScore = freq[word[0]];
            var suffixScore = freq[word[^1]];
            if (word.Length >= 3)
            {
                prefixScore += freq[word[1]];   // second char from front
                suffixScore += freq[word[^2]];  // second char from back
            }

            foreach (var c in word)
            {
                if (--freq[c] < 0)
                    return false;
            }

            if (prefixScore > suffixScore)
            {
                var buffer = word.ToCharArray();
                Array.Reverse(buffer);
                word = new string(buffer);
            }

            return true;
        }

        bool TryNext(int row, int col, int index, Span<bool> visited)
        {
            if (index == word.Length)
                return true;

            // Bounds check promoted above flat-index computation to skip a multiplication on OOB calls
            if (row < 0 || row >= m ||
                col < 0 || col >= n)
                return false;

            var i = row * n + col; // Now computed only for in-bounds cells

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