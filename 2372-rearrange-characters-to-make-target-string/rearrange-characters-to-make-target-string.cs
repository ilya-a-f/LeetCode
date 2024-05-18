public class Solution
{
    public int RearrangeCharacters(string s, string target) =>
        Count(s).Zip(Count(target)).Where(p => p.Second != 0).Min(p => p.First / p.Second);

    public int[] Count(string characters)
    {
        var counter = new int['z' - 'a' + 1];

        foreach (var c in characters)
            counter[c - 'a'] += 1;

        return counter;
    }
}