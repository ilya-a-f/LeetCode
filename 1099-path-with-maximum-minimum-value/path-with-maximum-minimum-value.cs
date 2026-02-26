public class Solution
{
    public int MaximumMinimumPath(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        var left = 0;
        var right = FindMaxScore();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (!CheckScore(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return right;

        int FindMaxScore()
        {
            var maxScore = 0;

            foreach (var row in grid)
            foreach (var score in row)
            {
                maxScore = Math.Max(score, maxScore);
            }
            
            return maxScore;
        }

        bool CheckScore(int score)
        {
            var uf = new UnionFind(m * n);

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                if (grid[i][j] < score)
                    continue;

                var index = i * n + j;

                if (i > 0 && grid[i - 1][j] >= score)
                    uf.Union(index, index - n);

                if (j > 0 && grid[i][j - 1] >= score)
                    uf.Union(index, index - 1);
            }

            return uf.Find(0) == uf.Find(m * n - 1);
        }
    }
}

public class UnionFind(int n)
{
    int[] roots = [..Enumerable.Range(0, n)];
    int[] sizes = [..Enumerable.Repeat(1, n)];
    public int Components { get; private set; } = n;
  
    public int Find(int x)
    {
        if (roots[x] != x)
            roots[x] = Find(roots[x]);
  
        return roots[x];
    }  
  
    public bool Union(int x1, int x2)
    {
        var root1 = Find(x1);
        var root2 = Find(x2);
  
        if (root1 == root2)
            return false;
  
        if (sizes[root1] < sizes[root2])
            (root1, root2) = (root2, root1);
  
        sizes[root1] += sizes[root2];
        roots[root2] = root1;
        Components -= 1;
        return true;
    }
}