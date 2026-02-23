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