public class Solution
{
    public int NumberOfComponents(int[][] properties, int k)
    {
        var n = properties.Length;
        var uf = new UnionFind(n);
        
        // Convert to HashSets for O(1) lookup, automatically handles duplicates
        var propertySets = new HashSet<int>[n];
        for (var i = 0; i < n; i++)
        {
            propertySets[i] = new HashSet<int>(properties[i]);
        }

        for (var i = 0; i < n; i++)
        {
            for (var j = 0; j < i; j++)
            {
                if (Intersect(i, j))
                    uf.Union(i, j);
            }
        }

        return uf.Components;

        bool Intersect(int a, int b)
        {
            // Iterate through smaller set for optimal performance
            var setA = propertySets[a];
            var setB = propertySets[b];
            var smaller = setA.Count < setB.Count ? setA : setB;
            var larger = setA.Count < setB.Count ? setB : setA;
            
            var common = 0;
            foreach (var item in smaller)
            {
                if (larger.Contains(item)) // O(1) average lookup
                {
                    common++;
                    if (common >= k) // Early termination
                        return true;
                }
            }
            return false;
        }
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