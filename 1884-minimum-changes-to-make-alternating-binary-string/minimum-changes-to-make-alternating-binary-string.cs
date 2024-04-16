public class Solution
{
    public int MinOperations(string s)
    {
        var count = s.Zip(Enumerable.Repeat("01", s.Length).SelectMany(c => c)).Count(p => p.First != p.Second);
        return Math.Min(count, s.Length - count);
    }
}