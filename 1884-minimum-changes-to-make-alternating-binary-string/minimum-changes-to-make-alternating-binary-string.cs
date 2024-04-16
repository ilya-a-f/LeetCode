public class Solution
{
    public int MinOperations(string s)
    {
        var count = Pattern().Zip(s).Count(p => p.First != p.Second);
        return Math.Min(count, s.Length - count);
    }

    public IEnumerable<char> Pattern(char ch = '0')
    {
        while (true)
            yield return ch = (ch == '0' ? '1' : '0');
    }
}