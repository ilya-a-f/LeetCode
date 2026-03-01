public class Solution
{
    public int NumDistinctIslands(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var uf = new UnionFind(m * n);
        var dict = new Dictionary<int, HashCode>();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 0)
                continue;
            
            var index = i * n + j;

            if (i > 0 && grid[i - 1][j] == 1)
                uf.Union(index, index - n);
            
            if (j > 0 && grid[i][j - 1] == 1)
                uf.Union(index, index - 1);   
        }

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 0)
                continue;
            
            var index = i * n + j;
            var root = uf.Find(index);

            var hash = dict.GetValueOrDefault(root);
            hash.Add(index / n - root / n);
            hash.Add(index % n - root % n);
            dict[root] = hash;
        }

        var distinct = new HashSet<int>();
        foreach (var kv in dict)
            distinct.Add(kv.Value.ToHashCode());

        return distinct.Count;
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