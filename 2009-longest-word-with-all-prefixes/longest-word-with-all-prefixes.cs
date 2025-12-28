public class Solution
{
    public class Node
    {
        public bool IsEnd { get; set; }

        public Dictionary<char, Node> Children { get; } = new();

        public void Add(string word)
        {
            var node = this;

            foreach (var c in word)
            {
                if (!node.Children.TryGetValue(c, out var child))
                    node.Children[c] = child = new();

                node = child;
            }

            node.IsEnd = true;
        }

        // Check if all prefixes of a word exist in the trie
        public bool HasAllPrefixes(string word)
        {
            var node = this;
            foreach (var c in word)
            {
                if (!node.Children.TryGetValue(c, out node) || !node.IsEnd)
                    return false;
            }
            return true;
        }
    }

    public string LongestWord(string[] words)
    {
        var root = new Node() { IsEnd = true };

        foreach (var word in words)
            root.Add(word);

        // Sort by length (descending) then lexicographically (ascending)
        // This allows us to return the first valid word we find
        Array.Sort(words, (a, b) =>
            a.Length != b.Length ? b.Length.CompareTo(a.Length) : string.CompareOrdinal(a, b));

        // Check each word in sorted order - first valid word is the answer
        foreach (var word in words)
        {
            if (root.HasAllPrefixes(word))
                return word;
        }

        return string.Empty;
    }
}