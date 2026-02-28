using StringSet = System.Collections.Generic.SortedSet<string>;
using static System.StringComparer;

public class Solution
{
    public IList<string> GenerateSentences(
        IList<IList<string>> synonyms,
        string text)
    {
        Dictionary<string, StringSet> words = new();
        Dictionary<string, string> roots = new();

        foreach (var synonym in synonyms)
            Union(synonym[0], synonym[1]);

        var groups = Array.ConvertAll(text.Split(),
            word => words[Find(word)].ToList());

        var buffer = new List<string>();
        var result = new List<string>();
        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            if (index == groups.Length)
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

        string Find(string x)
        {
            if (!roots.TryGetValue(x, out var root))
            {
                words[x] = new(Ordinal) { x };
                roots[x] = root = x;
            }

            return root == x ? x : roots[x] = Find(root);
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
            words.Remove(root2);
            return true;
        }
    }
}