public class Solution
{
    public IList<string> GenerateSentences(
        IList<IList<string>> synonyms,
        string text)
    {
        var uf = new UnionFind();
        var split = text.Split();
        var count = split.Length;

        foreach (var synonym in synonyms)
            uf.Union(synonym[0], synonym[1]);

        foreach (var w in uf.words)
            w.Value.Sort(StringComparer.Ordinal);

        var buffer = new string[count];
        var result = new List<string>();
        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            if (index == buffer.Length)
            {
                result.Add(string.Join(' ', buffer));
                return;
            }

            var root = uf.Find(split[index]);

            foreach (var word in uf.words[root])
            {
                buffer[index] = word;
                Generate(index + 1);
            }
        }
    }
}

public class UnionFind
{
    public Dictionary<string, string> roots = new();

    public Dictionary<string, List<string>> words = new();

    public string Find(string x)
    {
        if (!roots.TryGetValue(x, out var root))
        {
            words[x] = new() { x };
            roots[x] = root = x;
        }

        return root == x ? x : roots[x] = Find(root);
    }

    public bool Union(string x1, string x2)
    {
        var root1 = Find(x1);
        var root2 = Find(x2);

        if (root1 == root2)
            return false;

        if (words[root1].Count < words[root2].Count)
            (root1, root2) = (root2, root1);

        words[root1].AddRange(words[root2]);
        roots[root2] = root1;
        words.Remove(root2);
        return true;
    }
}