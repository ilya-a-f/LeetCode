public class Solution
{
    public int MinExtraChar(string s, string[] dictionary)
    {
        var n = s.Length;
        var dp = new int[n];
        var trie = new TrieNode();
        Array.Fill(dp, int.MaxValue);
        var bestSoFar = 0;

        foreach (var word in dictionary)
            trie.Insert(word);

        for (var i = 0; i < n; i++)
        {
            dp[i] = Math.Min(dp[i], bestSoFar + 1);

            var node = trie;

            for (var j = i; j < n; j++)
            {
                if (!node.Children.TryGetValue(s[j], out node))
                    break;

                if (node.IsWordEnd)
                    dp[j] = Math.Min(dp[j], bestSoFar);
            }

            bestSoFar = dp[i];
        }

        return bestSoFar;
    }
}

public class TrieNode
{
    public bool IsWordEnd;

    public readonly Dictionary<char, TrieNode> Children = [];

    public void Insert(string word)
    {
        var node = this;

        foreach (var c in word)
        {
            if (!node.Children.TryGetValue(c, out var child))
                node.Children[c] = child = new();
            
            node = child;
        }

        node.IsWordEnd = true;
    }
}