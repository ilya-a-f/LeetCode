public class Solution
{
    public bool IsBipartite(int[][] graph)
    {
        var n = graph.Length;
        var uf = new UnionFind(n);
        var dict = new Dictionary<int, int>();

        for (var u = 0; u < n; u++)
        foreach (var v in graph[u])
        {
            if (uf.Find(u) == uf.Find(v))
                return false;

            if (!dict.TryAdd(u, v))
                uf.Union(dict[u], v);

            if (!dict.TryAdd(v, u))
                uf.Union(dict[v], u);
        }

        return true;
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