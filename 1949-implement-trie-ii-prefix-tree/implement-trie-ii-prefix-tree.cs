public class Trie
{
    int WordsEndedHere;
    int PrefixEndedHere;
    LowercaseEnglishLetters Children;

    public void Insert(string word)
    {
        var node = this;
        node.PrefixEndedHere++;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'] ??= new();
            node.PrefixEndedHere++;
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

        return node?.PrefixEndedHere ?? 0;
    }

    public void Erase(string word)
    {
        var node = this;
        node.PrefixEndedHere--;

        foreach (var c in word)
        {
            node = node.Children[c - 'a'];
            node.PrefixEndedHere--;
        }

        node.WordsEndedHere--;
    }

    [System.Runtime.CompilerServices.InlineArray('z' - 'a' + 1)]
    struct LowercaseEnglishLetters { Trie _elements; }
}