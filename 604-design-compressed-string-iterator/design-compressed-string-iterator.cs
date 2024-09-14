using System.Text.RegularExpressions;

public class StringIterator
{
    bool hasNext;
    IEnumerator<char> enumerator;

    public StringIterator(string compressedString)
    {
        enumerator = Decoder().GetEnumerator();
        hasNext = enumerator.MoveNext();

        IEnumerable<char> Decoder()
        {
            var regex = new Regex(@"(?<chr>\w)(?<cnt>\d+)");

            foreach (Match match in regex.Matches(compressedString))
            {
                var chr = match.Groups["chr"].Value;
                var cnt = match.Groups["cnt"].Value;
                var num = int.Parse(cnt);

                for (var i = 0; i < num; i++)
                    yield return chr[0];
            }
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
        else
            return ' ';
    }
    
    public bool HasNext() => hasNext;
}