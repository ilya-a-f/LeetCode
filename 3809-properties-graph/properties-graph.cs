public class Solution
{
    public int NumberOfComponents(int[][] properties, int k)
    {
        var n = properties.Length;
        var uf = new UnionFind(n);
        var arr = new BigInteger[n];

        for (var i = 0; i < n; i++)
        {
            foreach (var prop in properties[i])
            {
                arr[i] |= BigInteger.One << prop;
            }

            for (var j = 0; j < i; j++)
            {
                if (Intersect(i, j))
                    uf.Union(i, j);
            }
        }

        return uf.Components;

        bool Intersect(int a, int b) =>
            BigInteger.PopCount(arr[a] & arr[b]) >= k;
    }
}

public class UnionFind
{
    private int[] roots;
    private int[] sizes;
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