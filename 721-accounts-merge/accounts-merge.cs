public class Solution
{
    public IList<IList<string>> AccountsMerge(IList<IList<string>> accounts)
    {
        var uf = new UnionFind(accounts.Count);
        var dict = new Dictionary<string, int>();

        // Build email-to-account mapping and union connected accounts
        for (var i = 0; i < accounts.Count; i++)
        for (var j = 1; j < accounts[i].Count; j++)
        {
            var email = accounts[i][j];
            if (!dict.TryAdd(email, i))
                uf.Union(i, dict[email]);
        }

        // Group emails by root account using Dictionary instead of ToLookup
        var emailsByRoot = new Dictionary<int, List<string>>();
        foreach (var kv in dict)
        {
            var root = uf.Find(kv.Value);
            if (!emailsByRoot.TryGetValue(root, out var emailList))
            {
                emailList = new List<string>();
                emailsByRoot[root] = emailList;
            }
            emailList.Add(kv.Key);
        }

        // Build result with in-place sorting and direct list operations
        var result = new List<IList<string>>(emailsByRoot.Count);
        foreach (var kvp in emailsByRoot)
        {
            var emails = kvp.Value;
            emails.Sort(StringComparer.Ordinal); // In-place sort avoids allocation
            
            // Pre-allocate list with exact capacity and add elements directly
            var account = new List<string>(emails.Count + 1);
            account.Add(accounts[kvp.Key][0]); // Name first
            account.AddRange(emails); // Sorted emails
            
            result.Add(account);
        }

        return result;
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