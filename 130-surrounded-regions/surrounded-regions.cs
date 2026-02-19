public class Solution
{
    const char O = 'O';
    const char X = 'X';

    public void Solve(char[][] board)
    {
        var m = board.Length;
        var n = board[0].Length;
        var roots = new int[m * n];
        var sizes = new int[m * n];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var index = row * n + col;
            roots[index] = index;
            sizes[index] = 1;

            if (board[row][col] != O)
                continue;

            if (row > 0 && board[row - 1][col] == O)
                Union(index, index - n);
            
            if (col > 0 && board[row][col - 1] == O)
                Union(index, index - 1);
            
            if (row == 0 || row == m - 1 ||
                col == 0 || col == n - 1)
                Union(index, 0);
        }

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (board[row][col] == O &&
                Find(row * n + col) != Find(0))
                board[row][col] = X;
        }

        int Find(int x)
        {
            if (roots[x] != x)
                roots[x] = Find(roots[x]);
            
            return roots[x];
        }

        void Union(int x1, int x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return;
            
            if (sizes[root1] < sizes[root2])
                (root1, root2) = (root2, root1);
            
            sizes[root1] += sizes[root2];
            roots[root2] = root1;
        }
    }
}