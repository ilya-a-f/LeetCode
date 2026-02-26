public class Solution
{
    public int MinCost(int n, int[][] edges, int k)
    {
        if (k >= n)
            return 0;

        var uf = new UnionFind(n);
        Array.Sort(edges, (a, b) => a[2] - b[2]);

        foreach (var edge in edges)
        {
            if (uf.Union(edge[0], edge[1]) &&
                uf.Components == k)
                return edge[2];
        }

        throw new Exception("The input graph must be connected");
    }
}

public class UnionFind
{
    int[] roots;
    int[] sizes;
    public int Components { get; private set; }

    public UnionFind(int n)
    {
        Components = n;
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