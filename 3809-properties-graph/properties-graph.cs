using System.Numerics;

public class Solution
{
    const int MaxP = 100;

    public int NumberOfComponents(int[][] properties, int k)
    {
        var n = properties.Length;
        var uf = new UnionFind(n);
        var bits = new long[n][];

        for (var i = 0; i < n; i++)
        {
            bits[i] = new long[2]; // 2 longs cover bits 0-127 (we need 1-100)

            foreach (var prop in properties[i])
            {
                // Efficiently set bit: divide by 64 and mod 64 using bitwise ops
                bits[i][prop >> 6] |= (1L << (prop & 63));
            }

            for (var j = 0; j < i; j++)
            {
                if (Intersect(i, j))
                    uf.Union(i, j);
            }
        }

        return uf.Components;

        bool Intersect(int a, int b)
        {
            // Use hardware-accelerated POPCNT instruction for first 64 bits
            var common = BitOperations.PopCount((ulong)(bits[a][0] & bits[b][0]));
            if (common >= k)
                return true; // Early exit
            
            // Check second 64 bits only if needed
            common += BitOperations.PopCount((ulong)(bits[a][1] & bits[b][1]));
            return common >= k;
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