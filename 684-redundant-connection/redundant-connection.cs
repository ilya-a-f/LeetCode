public class Solution
{
    public int[] FindRedundantConnection(int[][] edges)
    {
        var n = edges.Length;
        var uf = new UnionFind(n + 1);
        var result = Array.Empty<int>();

        foreach (var edge in edges)
        {
            if (!uf.Union(edge[0], edge[1]))
                return edge;
        }

        throw new Exception("Invalid input");
    }
}

public class UnionFind(int n)
{
    int[] roots = [..Enumerable.Range(0, n)];
    int[] sizes = [..Enumerable.Repeat(1, n)];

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

        if (sizes[root1] > sizes[root2])
        {
            roots[root2] = root1;
            sizes[root1] += sizes[root2];
        }
        else
        {
            roots[root1] = root2;
            sizes[root2] += sizes[root1];
        }

        return true;
    }
}