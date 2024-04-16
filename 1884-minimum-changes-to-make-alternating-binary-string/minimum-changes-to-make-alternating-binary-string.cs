public class Solution
{
    public int MinOperations(string s) => Math.Min
    (
        s.Zip(Pattern('0')).Count(p => p.First != p.Second),
        s.Zip(Pattern('1')).Count(p => p.First != p.Second)
    );

    public IEnumerable<char> Pattern(char ch)
    {
        while (true)
        {
            yield return ch;
            ch = ch == '0' ? '1' : '0';
        }
    }
}