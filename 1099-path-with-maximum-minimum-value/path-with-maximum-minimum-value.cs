using Cell = (int Row, int Col, int Score);

public class Solution
{
    public int MaximumMinimumPath(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var cells = new Cell[m * n];
        var uf = new UnionFind(m * n);

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var index = row * n + col;
            var score = grid[row][col];
            cells[index] = new Cell(row, col, score);
        }
        
        Array.Sort(cells, (a, b) => b.Score - a.Score);

        foreach (var (row, col, score) in cells)
        {
            var index = row * n + col;

            if (row > 0 && grid[row - 1][col] >= score)
                uf.Union(index, index - n);

            if (col > 0 && grid[row][col - 1] >= score)
                uf.Union(index, index - 1);

            if (row + 1 < m && grid[row + 1][col] >= score)
                uf.Union(index, index + n);

            if (col + 1 < n && grid[row][col + 1] >= score)
                uf.Union(index, index + 1);

            if (uf.Find(0) == uf.Find(m * n - 1))
                return score;
        }

        throw new Exception("Unreachable code");
    }
}

public class UnionFind
{
    private int[] roots;
    private int[] sizes;

    public UnionFind(int n)
    {
        roots = new int[n];
        sizes = new int[n];

        for (var i = 0; i < n; i++)
        {
            roots[i] = i;
            sizes[i] = 1;
        }
    }

    public int Find(int x)
    {
        if (roots[x] != x)
            roots[x] = Find(roots[x]);
  
        return roots[x];
    }  
  
    public void Union(int x1, int x2)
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