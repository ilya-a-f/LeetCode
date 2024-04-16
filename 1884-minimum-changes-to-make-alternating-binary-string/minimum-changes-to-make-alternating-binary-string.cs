public class Solution
{
    public int MinOperations(string s)
    {
        var count = Pattern(s).Zip(s).Count(p => p.First == p.Second);
        return Math.Min(count, s.Length - count);
    }

    public IEnumerable<char> Pattern(string s)
    {
        for (var i = 0; i < s.Length; i++)
            yield return (char)(i % 2 + '0');
    }
}