public class Solution
{
    public int MinOperations(string s)
    {
        var min1 = s.Zip(Pattern()).Count(p => p.First != p.Second);
        var min2 = s.Zip(Pattern().Skip(1)).Count(p => p.First != p.Second);
        return Math.Min(min1, min2);
    }

    public IEnumerable<char> Pattern()
    {
        while (true)
        {
            yield return '0';
            yield return '1';
        }
    }
}