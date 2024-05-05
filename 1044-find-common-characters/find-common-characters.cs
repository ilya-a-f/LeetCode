public class Solution
{
    public IList<string> CommonChars(string[] words) => words
        .Select(word => CountCharacters(word).AsEnumerable())
        .Aggregate((a, c) => a.Zip(c, (n1, n2) => Math.Min(n1, n2)))
        .SelectMany((c, i) => new string((char)('a' + i), c))
        .Select(c => c.ToString())
        .ToList();

    public int[] CountCharacters(string characters)
    {
        var counter = new int['z' - 'a' + 1];

        foreach (var c in characters)
            counter[c - 'a'] += 1;

        return counter;
    }
}