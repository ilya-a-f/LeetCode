public class Solution
{
    public int NumberOfComponents(int[][] properties, int k)
    {
        var n = properties.Length;
        var uf = new UnionFind(n);
        var sets = new HashSet<int>[n]; // Changed from BitArray to HashSet for sparse data efficiency

        for (var i = 0; i < n; i++)
        {
            // Store unique properties in HashSet (automatic deduplication)
            sets[i] = new HashSet<int>(properties[i]);

            for (var j = 0; j < i; j++)
            {
                if (Intersect(i, j))
                    uf.Union(i, j);
            }
        }

        return uf.Components;

        bool Intersect(int a, int b)
        {
            // Always iterate through the smaller set for efficiency
            var (smaller, larger) = sets[a].Count <= sets[b].Count 
                ? (sets[a], sets[b]) 
                : (sets[b], sets[a]);
            
            var common = 0;
            foreach (var val in smaller)
            {
                // O(1) lookup in HashSet with early termination
                if (larger.Contains(val) && ++common >= k)
                    return true;
            }

            return false;
        }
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