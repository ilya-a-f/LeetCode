public class Solution
{
    public int FindCircleNum(int[][] isConnected)
    {
        var n = isConnected.Length;
        var uf = new UnionFind(n);
        var result = 0;

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            if (isConnected[i][j] == 1)
                uf.Union(i, j);
        }

        for (var i = 0; i < n; i++)
        {
            if (uf.IsRoot(i))
                result += 1;
        }

        return result;
    }
}

public class UnionFind
{
    int[] roots;
    int[] sizes;

    public UnionFind(int n)
    {
        roots = new int[n];
        sizes = new int[n];

        for (var i = 0; i < n; i++)
        {
            roots[i] = i;
            sizes[i] = 1;
        }
    }

    public bool IsRoot(int x)
    {
        return roots[x] == x;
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
  
        if (sizes[root1] > sizes[root2])
        {
            roots[root2] = root1;
            sizes[root1] += sizes[root2];
        }
        else
        {
            roots[root1] = root2;
            sizes[root2] += sizes[root1];
        }
  
        return true;
    }
}