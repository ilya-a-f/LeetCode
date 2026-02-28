public class Solution
{
    public IList<string> GenerateSentences(IList<IList<string>> synonyms, string text)
    {
        Dictionary<string, int> sizes = new();
        Dictionary<string, string> roots = new();
        Dictionary<string, SortedSet<string>> words = new();

        foreach (var synonym in synonyms)
            Union(synonym[0], synonym[1]);
        
        var buffer = new StringBuilder();
        var result = new List<string>();
        var splitted = text.Split();
        Generate(index: 0);

        //result.Sort(StringComparer.Ordinal);
        return result;

        void Generate(int index)
        {
            if (index == splitted.Length)
            {
                result.Add(buffer.ToString());
                return;
            }

            var length = buffer.Length;
            var word = splitted[index];
            var root = Find(word);
            
            foreach (var synonym in words[root])
            {
                if (length != 0)
                    buffer.Append(' ');

                buffer.Append(synonym);
                Generate(index + 1);
                buffer.Length = length;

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
            
            roots[x] = x;
            sizes[x] = 1;
            words[x] = new(StringComparer.Ordinal);
            words[x].Add(x);
            return x;
        }

        bool Union(string x1, string x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return false;

            if (sizes[root1] < sizes[root2])
                (root1, root2) = (root2, root1);
            
            words[root1].UnionWith(words[root2]);
            sizes[root1] += sizes[root2];
            roots[root2] = root1;            
            return true;
        }
    }
}
