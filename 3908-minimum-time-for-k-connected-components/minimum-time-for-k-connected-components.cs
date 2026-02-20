public class Solution
{
    public int MinTime(int n, int[][] edges, int k)
    {
        Array.Sort(edges, (a, b) => b[2].CompareTo(a[2]));
        var uf = new UnionFind(n);

        foreach (var edge in edges)
        {
            uf.Union(edge[0], edge[1]);
            if (uf.Components < k)
                return edge[2];
        }

        return 0;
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