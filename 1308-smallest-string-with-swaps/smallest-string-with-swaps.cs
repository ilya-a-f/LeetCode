public class Solution
{
    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
    {
        var uf = new UnionFind(s.Length);

        foreach (var pair in pairs)
            uf.Union(pair[0], pair[1]);
        
        var dict = new Dictionary<int, List<char>>();

        for (var i = 0; i < s.Length; i++)
        {
            var root = uf.Find(i);
            if (!dict.TryGetValue(root, out var list))
                dict[root] = list = new();
            
            list.Add(s[i]);
        }

        foreach (var list in dict.Values)
        {
            list.Sort();
            list.Reverse();
        }

        var result = new StringBuilder(s.Length);

        for (var i = 0; i < s.Length; i++)
        {
            var root = uf.Find(i);
            var list = dict[root];
            result.Append(list[^1]);
            list.RemoveAt(list.Count - 1);
        }

        return result.ToString();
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