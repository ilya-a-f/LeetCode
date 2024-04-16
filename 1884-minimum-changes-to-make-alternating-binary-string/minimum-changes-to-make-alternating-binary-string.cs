public class Solution
{
    public int MinOperations(string s) => Math.Min
    (
        s.Zip(Enumerable.Repeat("01", s.Length).SelectMany(c => c)).Count(p => p.First != p.Second),
        s.Zip(Enumerable.Repeat("10", s.Length).SelectMany(c => c)).Count(p => p.First != p.Second)
    );
}