public class Solution
{
    record struct Edge(int Source, int Target, int Distance);

    public int MinCostConnectPoints(int[][] points)
    {
        var result = 0;
        var n = points.Length;
        var uf = new UnionFind(n);
        var edges = new List<Edge>(n * (n - 1) / 2);

        for (var i = 0; i < n; i++)
        for (var j = 0; j < i; j++)
        {
            var distance =
                Math.Abs(points[i][0] - points[j][0]) +
                Math.Abs(points[i][1] - points[j][1]);

            edges.Add(new Edge(i, j, distance));
        }

        edges.Sort((a, b) => a.Distance - b.Distance);

        foreach (var edge in edges)
        {
            if (uf.Union(edge.Source, edge.Target))
                result += edge.Distance;

            if (uf.Components == 1)
                break;
        }

        return result;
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