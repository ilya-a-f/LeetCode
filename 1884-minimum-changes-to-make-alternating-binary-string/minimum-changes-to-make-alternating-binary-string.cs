public class Solution
{
    public int MinOperations(string s)
    {
        var count = Enumerable.Repeat("01", s.Length / 2 + 1)
            .SelectMany(c => c)
            .Zip(s)
            .Count(p => p.First == p.Second);

        return Math.Min(count, s.Length - count);
    }
}