public class Solution
{
    public int MinimumHammingDistance(int[] source, int[] target, int[][] allowedSwaps)
    {
        var n = source.Length;
        var uf = new UnionFind(n);

        foreach (var swap in allowedSwaps)
            uf.Union(swap[0], swap[1]);

        var result = 0;
        var dict = new Dictionary<int, Dictionary<int, int>>();

        for (var i = 0; i < n; i++)
        {
            if (source[i] == target[i])
                continue;

            var root = uf.Find(i);

            if (!dict.TryGetValue(root, out var counter))
                dict[root] = counter = new();

            counter.TryAdd(source[i], 0);
            counter.TryAdd(target[i], 0);

            result += ++counter[source[i]] > 0 ? +1 : -1;
            result += --counter[target[i]] < 0 ? +1 : -1;
        }

        return result / 2;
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