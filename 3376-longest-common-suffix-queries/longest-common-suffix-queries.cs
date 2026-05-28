public class Solution
{
    public int[] StringIndices(string[] wordsContainer, string[] wordsQuery)
    {
        var n = wordsQuery.Length;
        var ans = new int[n];
        var root = new Node();

        for (var i = 0; i < wordsContainer.Length; i++)
            root.AddReversed(wordsContainer[i], i);

        return Array.ConvertAll(wordsQuery, root.FindAnswer);
    }
}

public class Node
{
    int Index = int.MaxValue;
    int Length = int.MaxValue;
    Dictionary<char, Node> Children = new();

    public void AddReversed(string word, int index)
    {
        var node = this;
        SetNodeProperties(node);

        for (var i = 1; i <= word.Length; i++)
        {
            var chr = word[^i];

            if (!node.Children.TryGetValue(chr, out var child))
                node.Children[chr] = child = new();

            SetNodeProperties(child);
            node = child;
        }

        void SetNodeProperties(Node node)
        {
            if (node.Length > word.Length ||
            node.Length == word.Length && node.Index > index)
            {
                node.Length = word.Length;
                node.Index = index;
            }
        }
    }

    public int FindAnswer(string query)
    {
        var node = this;
        var answer = this.Index;

        for (var i = 1; i <= query.Length; i++)
        {
            var chr = query[^i];

            if (!node.Children.TryGetValue(chr, out node))
                break;
            
            answer = node.Index;
        }

        return answer;
    }
}