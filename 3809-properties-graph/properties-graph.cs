public class Solution
{
    public int NumberOfComponents(int[][] properties, int k)
    {
        var n = properties.Length;
        var uf = new UnionFind(n);
        
        // Sort all arrays upfront and count distinct elements
        var distinctCounts = new int[n];
        for (var i = 0; i < n; i++)
        {
            Array.Sort(properties[i]);
            distinctCounts[i] = CountDistinct(properties[i]);
        }

        for (var i = 0; i < n; i++)
        {
            // Skip if this array can't possibly have k common elements
            if (distinctCounts[i] < k)
                continue;
                
            for (var j = 0; j < i; j++)
            {
                // Skip if either array has fewer than k distinct elements
                if (distinctCounts[j] < k)
                    continue;
                    
                if (Intersect(i, j))
                    uf.Union(i, j);
            }
        }

        return uf.Components;

        int CountDistinct(int[] arr)
        {
            if (arr.Length == 0) return 0;
            var count = 1;
            var prev = arr[0];
            for (var idx = 1; idx < arr.Length; idx++)
            {
                if (arr[idx] != prev)
                {
                    count++;
                    prev = arr[idx];
                }
            }
            return count;
        }

        bool Intersect(int a, int b)
        {
            // Always iterate through the smaller array for better performance
            if (properties[a].Length > properties[b].Length)
                (a, b) = (b, a);
            
            var prev = 0;
            var index = 0;
            var common = 0;

            foreach (var num in properties[a])
            {
                if (prev == (prev = num))
                    continue;

                while (index < properties[b].Length &&
                    properties[b][index] < num)
                    index += 1;

                if (index < properties[b].Length &&
                    properties[b][index] == num)
                    common += 1;

                if (common >= k)
                    return true;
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