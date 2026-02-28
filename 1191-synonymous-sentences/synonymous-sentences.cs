public class Solution
{
    public IList<string> GenerateSentences(
        IList<IList<string>> synonyms,
        string text)
    {
        var uf = new UnionFind();
        var buffer = new List<string>();
        var result = new List<string>();
        var groups = new List<List<string>>();

        foreach (var synonym in synonyms)
        {
            uf.Union(synonym[0], synonym[1]);
        }

        foreach (var word in text.Split())
        {
            var group = uf.GetComponent(word).ToList();
            group.Sort(StringComparer.Ordinal);
            groups.Add(group);
        }

        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            if (index == groups.Count)
            {
                result.Add(string.Join(' ', buffer));
                return;
            }

            foreach (var word in groups[index])
            {
                buffer.Add(word);
                Generate(index + 1);
                buffer.RemoveAt(buffer.Count - 1);
            }
        }
    }
}

public class UnionFind
{
    Dictionary<string, string> roots = new();

    Dictionary<string, List<string>> words = new();

    public IReadOnlyList<string> GetComponent(string x)
    {
        var root = Find(x);
        return words[root].AsReadOnly();
    }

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