public class Solution
{
    public int MinOperations(string s)
    {
        var count = Pattern().Zip(s).Count(p => p.First == p.Second);
        return Math.Min(count, s.Length - count);
    }

    public IEnumerable<char> Pattern()
    {
        for (var ch = '0'; true; ch = (ch is '0' ? '1': '0'))
            yield return ch;
    }
}