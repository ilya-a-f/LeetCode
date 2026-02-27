public class Solution
{
    public IList<IList<string>> AccountsMerge(IList<IList<string>> accounts)
    {
        var uf = new UnionFind(accounts.Count);
        var dict = new Dictionary<string, int>();

        for (var i = 0; i < accounts.Count; i++)
        for (var j = 1; j < accounts[i].Count; j++)
        {
            var email = accounts[i][j];
            if (!dict.TryAdd(email, i))
                uf.Union(i, dict[email]);
        }

        var merged = dict
            .GroupBy(kv => uf.Find(kv.Value), kv => kv.Key)
            .ToDictionary(g => g.Key);
        
        var result = new List<IList<string>>();
        foreach (var account in merged)
        {
            var index = account.Key;
            var emails = account.Value;
            var name = accounts[index][0];
            var person = new List<string>();
            person.Add(name);
            person.AddRange(emails.Order(StringComparer.Ordinal));
            result.Add(person);
        }

        return result;



/*
        foreach (var p in pp)
            Console.WriteLine($"key={p.Key} value={string.Join(',', p.Value)}");

        var result = new List<List<string>>();
        var mapper = new Dictionary<int, int>();
        var emails = new List<HashSet<string>>();

        for (var i = 0; i < accounts.Count; i++)
        {
            var person = uf.Find(i);
            var name = accounts[person][0];

            if (!mapper.TryGetValue(person, out var index))
            {
                mapper[person] = index = result.Count;
                result.Add(new([name]));
                emails.Add(new());
            }

            for (var j = 1; j < accounts[i].Count; j++)
            {
                emails[index].Add(accounts[i][j]);
            }
        }

        for (var i = 0; i < result.Count; i++)
        {
            var order = emails[i].Order(StringComparer.Ordinal);
            result[i].AddRange(order);
        }

        return result.ToList<IList<string>>();
    */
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