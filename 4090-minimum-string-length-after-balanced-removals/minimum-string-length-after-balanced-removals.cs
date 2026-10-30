public class Solution
{
    public int MinLengthAfterRemovals(string s) =>
        Math.Abs(s.Sum(c => (c == 'a') ? +1 : -1));
}