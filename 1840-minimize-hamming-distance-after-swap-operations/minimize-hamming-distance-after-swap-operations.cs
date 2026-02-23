public class Solution
{
    public int MinimumHammingDistance(int[] source, int[] target, int[][] allowedSwaps)
    {
        var n = source.Length;
        var uf = new UnionFind(n);

        foreach (var swap in allowedSwaps)
            uf.Union(swap[0], swap[1]);

        var dict = new Dictionary<int, Dictionary<int, int>>();

        for (var i = 0; i < n; i++)
        {
            var root = uf.Find(i);

            if (!dict.TryGetValue(root, out var counter))
                dict[root] = counter = new();

            counter[source[i]] = counter.GetValueOrDefault(source[i]) + 1;
            counter[target[i]] = counter.GetValueOrDefault(target[i]) - 1;
        }

        return dict.Sum(d => d.Value.Sum(kv => Math.Abs(kv.Value))) / 2;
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