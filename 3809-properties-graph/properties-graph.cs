public class Solution
{
    public int NumberOfComponents(int[][] properties, int k)
    {
        var n = properties.Length;
        var uf = new UnionFind(n);

        for (var i = 0; i < n; i++)
        {
            Array.Sort(properties[i]);

            for (var j = 0; j < i; j++)
            {
                if (Intersect(i, j))
                    uf.Union(i, j);
            }
        }

        return uf.Components;

        bool Intersect(int a, int b)
        {
            var prev = 0;
            var index = 0;
            var count = 0;

            foreach (var num in properties[a])
            {
                if (num == prev)
                    continue;
                
                while (index < properties[b].Length
                    && properties[b][index] < num)
                    index += 1;
                
                if (index < properties[b].Length
                    && properties[b][index] == num)
                    count += 1;
                
                if (count >= k)
                    return true;

                prev = num;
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