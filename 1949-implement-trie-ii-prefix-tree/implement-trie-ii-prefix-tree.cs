public class Trie
{
    int WordsEndedHere;
    int PrefixesEndedHere;
    LowercaseEnglishLetters Children;

    public void Insert(string word)
    {
        var node = this;
        node.PrefixesEndedHere++;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'] ??= new();
            node.PrefixesEndedHere++;
        }

        node.WordsEndedHere++;
    }

    public int CountWordsEqualTo(string word)
    {
        var node = this;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'];
            if (node == null)
                break;
        }

        return node?.WordsEndedHere ?? 0;
    }

    public int CountWordsStartingWith(string prefix)
    {
        var node = this;

        foreach (var c in prefix)
        {
            node = node.Children[c - 'a'];
            if (node == null)
                break;
        }

        return node?.PrefixesEndedHere ?? 0;
    }

    public void Erase(string word)
    {
        var node = this;
        node.PrefixesEndedHere--;

        foreach (var c in word)
        {
            var child = node.Children[c - 'a'];
            if (--child.PrefixesEndedHere == 0)
                node.Children[c - 'a'] = null;

            node = node.Children[c - 'a'];
            if (node == null)
                break;
        }

        node?.WordsEndedHere -= 1;
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct LowercaseEnglishLetters { Trie _elements; }
}