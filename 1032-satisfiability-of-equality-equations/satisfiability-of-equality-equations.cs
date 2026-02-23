public class Solution
{
    public bool EquationsPossible(string[] equations)
    {
        var uf = new UnionFind('z' - 'a' + 1);

        foreach (var equation in equations)
        {
            if (equation[1] == '=')
            {
                var x = equation[0] - 'a';
                var y = equation[3] - 'a';

                uf.Union(x, y);
            }
        }

        foreach (var equation in equations)
        {
            if (equation[1] == '!')
            {
                var x = equation[0] - 'a';
                var y = equation[3] - 'a';

                if (uf.Find(x) == uf.Find(y))
                    return false;
            }
        }

        return true;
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
  
    public int Find(int x)
    {
        if (roots[x] != x)
            roots[x] = Find(roots[x]);
  
        return roots[x];
    }  
  
    public void Union(int x1, int x2)
    {
        var root1 = Find(x1);
        var root2 = Find(x2);
  
        if (root1 == root2)
            return;
  
        if (sizes[root1] < sizes[root2])
            (root1, root2) = (root2, root1);
  
        sizes[root1] += sizes[root2];
        roots[root2] = root1;
    }
}