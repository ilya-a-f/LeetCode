public class Solution
{
    public int MinLengthAfterRemovals(string s) =>
        s.Length - 2 * Math.Min(s.Count('a'), s.Count('b'));
}