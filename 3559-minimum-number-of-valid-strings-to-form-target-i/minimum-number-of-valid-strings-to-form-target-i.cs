public class Solution
{
    public int MinValidStrings(string[] words, string target)
    {        
        var s = target;
        var n = s.Length;
        var bestSoFar = 0;
        var dp = new int[n];
        var trie = new TrieNode();

        Array.Fill(dp, int.MaxValue);
        Array.ForEach(words, trie.Insert);

        for (var i = 0; i < n; i++)
        {
            if (bestSoFar == int.MaxValue)
                break;

            var node = trie;

            for (var j = i; j < n; j++)
            {
                node = node.Children[s[j] - 'a'];

                if (node == null)
                    break;

                dp[j] = Math.Min(dp[j], bestSoFar + 1);
            }

            bestSoFar = dp[i];
        }

        return bestSoFar == int.MaxValue ? -1 : bestSoFar;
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