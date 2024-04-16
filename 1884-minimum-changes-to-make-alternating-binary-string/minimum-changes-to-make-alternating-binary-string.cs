public class Solution
{
    public int MinOperations(string s) =>
        Math.Min
        (
            StartWith('0').Zip(s).Count(p => p.First != p.Second),
            StartWith('1').Zip(s).Count(p => p.First != p.Second)
        );

    public IEnumerable<char> StartWith(char ch)
    {
        while(true)
        {
            yield return ch;
            ch = ch == '0' ? '1' : '0';
        }
    }
}