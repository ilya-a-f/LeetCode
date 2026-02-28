using StringSet = System.Collections.Generic.SortedSet<string>;
using static System.StringComparer;

public class Solution
{
    public IList<string> GenerateSentences(IList<IList<string>> synonyms, string text)
    {
        Dictionary<string, StringSet> words = new();
        Dictionary<string, string> roots = new();

        foreach (var synonym in synonyms)
            Union(synonym[0], synonym[1]);

        var buffer = new List<string>();
        var result = new List<string>();
        var split = text.Split();
        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            if (index == split.Length)
            {
                result.Add(string.Join(' ', buffer));
                return;
            }

            var root = Find(split[index]);

            foreach (var word in words[root])
            {
                buffer.Add(word);
                Generate(index + 1);
                buffer.RemoveAt(buffer.Count - 1);
            }
        }

        string Find(string x)
        {
            if (roots.TryGetValue(x, out var root))
            {
                if (root == x)
                    return x;

                return roots[x] = Find(root);
            }

            words[x] = new(Ordinal) { x };
            roots[x] = x;
            return x;
        }

        bool Union(string x1, string x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return false;

            if (words[root1].Count < words[root2].Count)
                (root1, root2) = (root2, root1);

            words[root1].UnionWith(words[root2]);
            roots[root2] = root1;
            return true;
        }
    }
}
