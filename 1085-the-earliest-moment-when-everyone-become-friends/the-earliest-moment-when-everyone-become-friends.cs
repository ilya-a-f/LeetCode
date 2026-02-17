public class Solution
{
    public int EarliestAcq(int[][] logs, int n)
    {
        var uf = new UnionFind(n);
        var items = logs.Select(log => (log, log[0]));
        var queue = new PriorityQueue<int[], int>(items);

        while (queue.TryDequeue(out var log, out var time))
        {
            uf.Union(log[1], log[2]);

            if (uf.Components == 1)
                return time;
        }

        return -1;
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
