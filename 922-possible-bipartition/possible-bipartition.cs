public class Solution
{
    public bool PossibleBipartition(int n, int[][] dislikes)
    {
        var uf = new UnionFind(n);
        var dic = new Dictionary<int, int>();

        foreach (var dis in dislikes)
        {
            var a = dis[0] - 1;
            var b = dis[1] - 1;

            if (uf.Find(a) == uf.Find(b))
                return false;

            if (!dic.TryAdd(a, b))
                uf.Union(dic[a], b);

            if (!dic.TryAdd(b, a))
                uf.Union(dic[b], a);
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