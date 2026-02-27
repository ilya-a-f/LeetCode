public class Solution
{
    public IList<IList<string>> AccountsMerge(IList<IList<string>> accounts)
    {
        var n = accounts.Count;
        var uf = new UnionFind(n);
        var mapping = new Dictionary<int, int>();
        var emails = new Dictionary<string, int>();
        var result = new List<List<string>>();

        for (var i = 0; i < n; i++)
        {
            var name = accounts[i][0];

            for (var j = 1; j < accounts[i].Count; j++)
            {
                var email = accounts[i][j];
                if (!emails.TryAdd(email, i))
                    uf.Union(i, emails[email]);
            }
        }

        for (var i = 0; i < n; i++)
        {
            var root = uf.Find(i);

            if (!mapping.TryGetValue(root, out var index))
            {
                mapping[root] = index = result.Count;
                result.Add(new());
                result[^1].Add(accounts[i][0]);
            }

            result[index].AddRange(accounts[i].Skip(1));
        }

        return result
            .Select(r => r
                .Skip(1)
                .Distinct()
                .Order(StringComparer.Ordinal)
                .Prepend(r[0])
                .ToList())
            .ToList<IList<string>>();
    }
}

public class UnionFind
{
    private int[] roots;
    private int[] sizes;
  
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