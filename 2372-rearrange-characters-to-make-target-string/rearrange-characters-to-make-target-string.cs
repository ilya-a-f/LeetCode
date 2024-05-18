public class Solution
{
    public int RearrangeCharacters(string s, string target) =>
        CountCharacters(s)
            .Zip(CountCharacters(target))
            .Where(p => p.Second != 0)
            .Min(p => p.First / p.Second);

    public int[] CountCharacters(string characters) =>
        Enumerable.Range('a', 'z' - 'a' + 1)
            .Select(a => characters.Count(c => c == a))
            .ToArray();
             /*
    {
        var counter = new int['z' - 'a' + 1];
        foreach (var ch in characters)
            counter[ch - 'a'] += 1;
        return counter;
    }
    */
}