public class Solution
{
    public int MinExtraChar(string s, string[] dictionary)
    {
        var n = s.Length;
        var bestSoFar = 0;
        var dp = new int[n];
        var trie = new TrieNode();

        Array.Fill(dp, int.MaxValue);
        Array.ForEach(dictionary, trie.Insert);

        for (var i = 0; i < n; i++)
        {
            var node = trie;

            for (var j = i; j < n; j++)
            {
                node = node.Children[s[j] - 'a'];

                if (node == null)
                    break;

                if (node.IsWordEnd)
                    dp[j] = Math.Min(dp[j], bestSoFar);
            }

            bestSoFar = dp[i] = Math.Min(dp[i], bestSoFar + 1);
        }

        return bestSoFar;
    }
}

public class TrieNode
{
    public bool IsWordEnd;

    public LowercaseEnglishLetters Children;

    public void Insert(string word)
    {
        var node = this;

        foreach (var c in word)
            node = node.Children[c - 'a'] ??= new();

        node.IsWordEnd = true;
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    public struct LowercaseEnglishLetters { TrieNode _elements; }
}