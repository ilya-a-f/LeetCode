public class Solution
{
    public int MinOperations(string s) => Math.Min
    (
        Pattern('0').Zip(s).Count(p => p.First != p.Second),
        Pattern('1').Zip(s).Count(p => p.First != p.Second)
    );

    public IEnumerable<char> Pattern(char ch)
    {
        while (true)
            yield return ch = (ch == '0' ? '1' : '0');
    }
}