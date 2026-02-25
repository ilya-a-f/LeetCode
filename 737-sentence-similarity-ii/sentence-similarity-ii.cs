public class Solution
{
    public bool AreSentencesSimilarTwo(
        string[] sentence1,
        string[] sentence2,
        IList<IList<string>> similarPairs)
    {
        if (sentence1.Length != sentence2.Length)
            return false;
        
        var uf = new UnionFind();

        foreach (var pair in similarPairs)
        {
            uf.Union(pair[0], pair[1]);
        }

        for (var i = 0; i < sentence1.Length; i++)
        {
            if (sentence1[i] == sentence2[i])
                continue;

            if (uf.Find(sentence1[i]) !=
                uf.Find(sentence2[i]))
                return false;
        }

        return true;
    }
}

public class UnionFind
{
    Dictionary<string, string> roots = new();
    Dictionary<string, int> sizes = new();

    public string Find(string s)
    {
        if (roots.TryAdd(s, s));
            sizes.TryAdd(s, 1);

        if (roots[s] != s)
            roots[s] = Find(roots[s]);

        return roots[s];
    }

    public void Union(string s1, string s2)
    {
        var root1 = Find(s1);
        var root2 = Find(s2);

        if (root1 == root2)
            return;

        if (sizes[root1] < sizes[root2])
            (root1, root2) = (root2, root1);

        sizes[root1] += sizes[root2];
        roots[root2] = root1;
    }
}