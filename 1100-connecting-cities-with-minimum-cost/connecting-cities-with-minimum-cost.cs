public class Solution
{
    private static readonly IComparer<int[]> comparer =
        Comparer<int[]>.Create((a, b) => a[2].CompareTo(b[2]));

    public int MinimumCost(int n, int[][] connections)
    {
        if (n <= 1)
            return 0;

        var result = 0;
        var uf = new UnionFind(n + 1);
        Array.Sort(connections, comparer);

        foreach (var connection in connections)
        {
            if (uf.Union(connection[0], connection[1]))
                result += connection[2];

            if (uf.Components <= 2)
                return result;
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