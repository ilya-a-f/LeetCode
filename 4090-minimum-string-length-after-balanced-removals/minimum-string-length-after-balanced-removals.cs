public class Solution
{
    public int MinLengthAfterRemovals(string s) =>
        Math.Abs(2 * s.Count('a') - s.Length);
}