using System.Text.RegularExpressions;

public class StringIterator
{
    bool hasNext;
    IEnumerator<char> enumerator;

    public StringIterator(string compressedString)
    {
        enumerator = Decode(compressedString).GetEnumerator();
        hasNext = enumerator.MoveNext();
    }

    private IEnumerable<char> Decode(string compressedString)
    {
        var regex = new Regex(@"(?<chr>\w)(?<num>\d+)");

        foreach (Match match in regex.Matches(compressedString))
        {
            var chr = match.Groups["chr"].Value[0];
            var num = int.Parse(match.Groups["num"].Value);

            for (var i = 0; i < num; i++)
                yield return chr;
        }
    }
    
    public char Next()
    {
        if (hasNext)
        {
            var chr = enumerator.Current;
            hasNext = enumerator.MoveNext();
            return chr;
        }

        return ' ';
    }
    
    public bool HasNext() => hasNext;
}

/**
 * Your StringIterator object will be instantiated and called as such:
 * StringIterator obj = new StringIterator(compressedString);
 * char param_1 = obj.Next();
 * bool param_2 = obj.HasNext();
 */