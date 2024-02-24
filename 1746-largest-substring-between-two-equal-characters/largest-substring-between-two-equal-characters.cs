public class Solution
{
    public int MaxLengthBetweenEqualCharacters(string s)
    {
        var result =
            from i in Enumerable.Range(0, s.Length)
            group i by s[i] into g
            select g.Last() - g.First() - 1;

        return result.Max();
    }
}