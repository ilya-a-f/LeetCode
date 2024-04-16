public class Solution
{
    public int MinOperations(string s)
    {
        var count = StartWith('0').Zip(s).Count(p => p.First != p.Second);
        return Math.Min(count, s.Length - count);
    }

    public IEnumerable<char> StartWith(char ch)
    {
        while(true)
        {
            yield return ch;
            ch = ch == '0' ? '1' : '0';
        }
    }
}