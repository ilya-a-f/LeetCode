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

            if (BigInteger.PopCount(arr[i]) < k)
                continue;

            for (var j = 0; j < i; j++)
            {
                if (BigInteger.PopCount(arr[j]) < k)
                    continue;

                if (Intersect(i, j))
                    uf.Union(i, j);
            }
        }

        return uf.Components;

        bool Intersect(int a, int b) =>
            BigInteger.PopCount(arr[a] & arr[b]) >= k;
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